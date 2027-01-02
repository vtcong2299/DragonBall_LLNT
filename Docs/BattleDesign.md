# Thiết kế hệ thống battle

Chốt ngày 2027-01-02, chưa code. Danh sách 55 khối và tướng nào cần khối nào: `SkillBlocks.md`. Chỉ số tướng: `HeroStats.md`.
Mục ghi "tạm" là số khởi điểm để thử, chỉnh trong config.

## Quy tắc đã chốt

- Chiêu lớn (`sys: 2`, skill đầu tiên sau đánh thường) dùng nộ. Skill chủ động khác dùng hồi chiêu. Nội tại chạy theo kích hoạt.
- Tướng tự tìm mục tiêu, tự đi, tự đánh. Di chuyển thẳng tới mục tiêu kèm lực tách, không dùng NavMesh.
- Tướng, quái, boss dùng chung một class `BattleUnit`, chỉ khác config.
- Thêm tướng = thêm config. Chỉ viết code khi gặp cơ chế chưa có khối.

## Cấu trúc

```mermaid
flowchart TD
    GC[GameController] -->|StartClass| BM[BattleManager]
    DC[DataCollection] --> HC[HeroConfig / MonsterConfig]
    HC --> SC[SkillConfig]
    SC --> SE[SkillEffect: 16 class con]
    BM -->|SetInfo| BU[BattleUnit]
    HC -.chỉ đọc.-> BU
    BU --> ST[UnitStats: chỉ số + modifier]
    BU --> MV[UnitMover: đi, lao, dịch chuyển]
    BU --> SR[SkillRunner: nộ, hồi chiêu, kích hoạt]
    BU --> BF[UnitBuffs: trạng thái, khiên, DoT]
    BU --> VW[UnitView: Spine, VFX, thanh máu]
    SR --> SE
```

| Class | Dạng | Việc |
|---|---|---|
| `BattleManager` | `CustomBehaviour`, có `StartClass` | Sinh đơn vị, giữ danh sách hai phe, tick, xét thắng thua |
| `BattleUnit` | `CustomBehaviour`, lấy từ pool, có `SetInfo` | Máu, nộ, FSM (`Vtcong.FSM`) |
| `UnitStats`, `UnitMover`, `SkillRunner`, `UnitBuffs` | class C# thường, `BattleUnit` giữ | Chia nhỏ việc của `BattleUnit` |
| `UnitView` | `CustomBehaviour` | Chỉ hiển thị, không tính toán |
| `TargetFinder`, `AreaQuery`, `DamageFormula` | `static class` | Chọn mục tiêu, lấy đơn vị trong vùng, tính sát thương |
| `HeroConfig`, `MonsterConfig` | `SerializedScriptableObject`, tra theo ID trong `DataCollection` | Chỉ số gốc và danh sách `SkillConfig` |

Code đặt ở `Assets/_GameBase/Scripts/Battle/`, chia `Unit`, `Skill`, `Skill/Effects`. Enum khai báo trong `EnumCollection`.

## Dạng của các khối

| Nhóm | Dạng | Xử lý ở |
|---|---|---|
| Kích hoạt (9) | `enum TriggerType` + `triggerValue`, `triggerLimit` | `SkillRunner` |
| Chọn mục tiêu (6) | `enum TargetType` | `TargetFinder` |
| Vùng trúng (7) | `enum AreaType` + `areaSize` | `AreaQuery` |
| Tiếp cận (4) | `enum ApproachType` + `range` | `UnitMover` |
| Ra đòn (4) | `enum DeliveryType` + `hitCount`, tốc độ đạn | `SkillRunner` |
| Hiệu ứng (16) | `abstract class SkillEffect`, mỗi khối một class con | Chính class đó |
| Trạng thái (9) | `enum StatusType` + thời gian, `value` (số đòn, loại sát thương) | `UnitBuffs` |

```csharp
[Serializable]
public abstract class SkillEffect
{
    public ApplyTo applyTo;      // HitTargets, Caster, Allies
    public float chance = 1f;

    // áp hiệu ứng lên một mục tiêu
    public abstract void Apply(SkillContext ctx, BattleUnit target);
}
```

`applyTo` cần có vì nhiều skill vừa đánh địch vừa buff mình hoặc cả đội (Arale "Quyền thường", Goku "Kaiouken").

Luật bắt buộc: `SkillEffect` không lưu trạng thái trận đấu. Thời gian còn lại, số tầng, số lần đã kích hoạt nằm ở `UnitBuffs` và
`SkillRunner` của từng đơn vị.

## Luồng tung skill

1. `SkillRunner` chọn skill: chiêu lớn khi đủ nộ, rồi skill hết hồi chiêu, cuối cùng là đánh thường.
2. `TargetFinder` chọn mục tiêu.
3. `UnitMover` tiếp cận: đi, lao, dịch chuyển hoặc đứng yên.
4. Chạy animation. Tới mốc trúng đòn thì ra đòn: trúng ngay, đạn bay, nhiều nhịp hoặc nảy.
5. `AreaQuery` lấy các đơn vị trúng.
6. Chạy lần lượt danh sách hiệu ứng.

Bị choáng hoặc chết ở bước 3-4 thì huỷ skill. Nộ và hồi chiêu chỉ trừ khi bắt đầu animation ở bước 4, nên bị huỷ lúc đang đi thì không mất.

## Nộ và hồi chiêu

| Luật | Giá trị tạm |
|---|---|
| Nộ tối đa | 1000 |
| Đầu trận | 0 |
| Mỗi đòn đánh thường | +100 |
| Nhận sát thương | +5 cho mỗi 1% máu tối đa bị mất |
| Tung chiêu lớn | Cần đủ 1000, trừ về 0 |
| Hồi chiêu skill thường | 8 giây, lần đầu chờ 3 giây |
| Nhịp đánh thường | 1,5 giây × 100 / Công tốc |

Mức 1000 chọn theo các số trong mô tả: Gotenks vào trận có 400 nộ, Vegito trừ 120, Super Saiyan Gohan cộng 100 cho cả đội.
Câm lặng chặn cả chiêu lớn lẫn skill thường, không chặn đánh thường và nội tại.

## Chỉ số và sát thương

- Chỉ số cuối = (gốc + cộng thẳng) × (1 + tổng %). Mỗi modifier ghi nguồn để gỡ đúng cái.
- Cùng nguồn, cùng chỉ số: làm mới thời gian, cộng tầng tới mức tối đa. Cùng trạng thái: giữ thời gian dài hơn.
- Thứ tự tính một đòn (tạm): né → Công × % → `DamageDealt` → giáp hoặc kháng ma (đã trừ xuyên) → `DamageTaken` → bạo kích →
  miễn sát thương hoặc chặn đòn → khiên → trừ máu → hút máu, phản đạn.
- Giảm theo giáp (tạm): × 100 / (100 + giáp).
- Sát thương phản đạn không phản lại lần nữa. Hiệu ứng từ nội tại không kích hoạt tiếp `OnAttack`, `OnSkillCast`, để không lặp vô hạn.

## Thứ tự làm

1. Lõi: config, `BattleUnit`, chỉ số, tìm mục tiêu, di chuyển, đánh thường, thắng thua.
2. 17 khối đợt 1, config 4 tướng 3 sao và 5 quái, trận thử.
3. 18 khối đợt 2, thử bằng Young Goku.
4. 12 khối đợt 3, rồi công cụ nhập tướng từ data demo.
5. 8 khối đợt 4 và cơ chế riêng: chỉ làm khi tới tướng cần.
