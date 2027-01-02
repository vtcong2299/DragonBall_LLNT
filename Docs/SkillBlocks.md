# Các khối cần làm cho hệ thống skill

Nguồn: mô tả skill tướng trong `Assets/_DragonBallDemo/Art/catalog.json` và trường `mv` trong `skills.json`. Tra ngày 2027-01-02.
Đã đọc 427 skill khác nhau của 84 tướng (bỏ skill trùng, phần lớn đòn đánh thường và các ID từ 90000).

Cột "Tướng" là số tướng cần khối đó, đếm theo từ khóa trong mô tả nên chỉ gần đúng. Cột "Đợt" là thứ tự nên làm:
1 = đủ cho tướng 3 sao, 2 = khối phổ biến, 3 = ít gặp, 4 = gặp tướng cần mới làm.

## 1. Kích hoạt (9)

| Khối | Dùng khi | Ví dụ | Đợt |
|---|---|---|---|
| `BasicAttack` | Đánh thường | Mọi tướng | 1 |
| `Active` | Chủ động, theo nộ hoặc hồi chiêu | Mọi tướng | 1 |
| `Always` | Từ đầu trận | Oolong "Oolong quyền" | 1 |
| `OnAttack(N)` | Mỗi N đòn đánh | Krillin "Thông Tuệ" (3 đòn) | 2 |
| `OnDamaged(N)` | Mỗi N lần bị đánh | Nappa "Saiya Kiên Nhẫn" (5 đòn) | 2 |
| `Periodic(giây)` | Lặp theo thời gian | Piccolo hồi máu mỗi 5 giây | 2 |
| `HpBelow(%)` | Máu xuống dưới ngưỡng, có giới hạn số lần | Ginyu "Tuyệt Cảnh Nghịch Chuyển" | 2 |
| `OnSkillCast` | Mỗi lần tung skill | Android 18 "Vô Hạn Năng Lượng" | 3 |
| `OnDeath` | Khi chết | Yamcha "Tối Giai Long Sáo", Cell "Trùng Sinh" | 3 |

## 2. Chọn mục tiêu (6)

| Khối | Ví dụ | Đợt |
|---|---|---|
| `Current` (địch đang đánh, mặc định là gần nhất) | Đa số skill | 1 |
| `Self` | Buff bản thân | 1 |
| `Random` | Young Goku "Tàn Ảnh Quyền" | 2 |
| `LowestHp` (địch hoặc đồng đội) | Hit "Đòn tức thân", Android 17 tạo khiên | 3 |
| `HighestHp` | Topha "Quyền chính nghĩa" | 4 |
| `HighestRage` | Gotenks (tiểu quỷ) | 4 |

## 3. Vùng trúng (7)

| Khối | `mv.geo` | Tướng | Đợt |
|---|---|---|---|
| `Single` | trống hoặc `lock` | Đa số | 1 |
| `Rect` (đường thẳng) | `rect`, dài `ext`, rộng `ang` | 46 | 1 |
| `CircleTarget` | `circle`, bán kính `ext` | 35 | 1 |
| `AllEnemies` | `team`, không có `self` | 43 (gộp với dòng dưới) | 1 |
| `AllAllies` | `team`, có `self` | | 2 |
| `CircleSelf` | `circlemine`, bán kính `ext` | 25 | 2 |
| `Sector` (quạt) | `sector`, bán kính `ext`, góc `ang` | 19 | 2 |

## 4. Tiếp cận (4)

| Khối | Tướng | Đợt |
|---|---|---|
| `Walk`: đi tới khi đủ `range` | Mọi tướng | 1 |
| `Teleport`: ra trước hoặc sau lưng | khoảng 25 | 2 |
| `Dash`: lao tới | khoảng 10 | 2 |
| `None`: tung tại chỗ (buff, khiên) | Skill có `self` | 2 |

## 5. Cách ra đòn (4)

| Khối | Ví dụ | Đợt |
|---|---|---|
| `Instant`: trúng theo mốc thời gian của animation | Cận chiến, tia sáng | 1 |
| `Projectile`: đạn bay tới rồi nổ | Lunch "Hỏa Tiễn Đồng" | 1 |
| `MultiHit`: chia sát thương thành nhiều nhịp | Yamcha "Lang Nha Quyền" (khoảng 20 tướng) | 2 |
| `Bounce`: nảy qua nhiều địch | Yamcha "Thao Khí Đạn", Badas | 4 |

## 6. Hiệu ứng (16)

| Khối | Tham số chính | Tướng | Đợt |
|---|---|---|---|
| `Damage` | % Công, % HP tối đa mục tiêu, vật lý/phép, cộng thêm khi địch đang bị choáng/làm chậm | khoảng 81 | 1 |
| `StatModifier` | chỉ số, cộng thẳng hoặc %, thời gian (0 = vĩnh viễn), cộng dồn tối đa | Gần như tất cả | 1 |
| `ApplyStatus` | trạng thái ở mục 7, thời gian | khoảng 50 | 1 |
| `Heal` | % Công hoặc % HP tối đa, hồi ngay hoặc theo giây | khoảng 42 | 2 |
| `Shield` | % HP tối đa, thời gian | khoảng 20 | 2 |
| `Knockback` | khoảng cách (`mv.push`) | khoảng 18 | 2 |
| `Lift` | độ cao (`mv.lift`) | khoảng 17 | 2 |
| `ChangeRage` | cộng hoặc trừ, số hoặc % | khoảng 15 | 2 |
| `DamageOverTime` | % Công hoặc % HP tối đa mỗi giây | khoảng 7 | 3 |
| `SelfCost` | trừ % HP tối đa bản thân | 5 | 3 |
| `Aura` | bán kính, hiệu ứng bên trong, bám theo người | khoảng 10 | 3 |
| `Zone` | vùng đứng yên trên sân, thời gian, hiệu ứng mỗi nhịp | 5 | 3 |
| `Summon` | đơn vị, % chỉ số, thời gian | 5 | 3 |
| `Revive` | % HP, số lần | 3 | 3 |
| `Execute` | hạ ngay khi địch dưới % HP | 3 | 4 |
| `Dispel` | xoá buff của địch | 1 (Ultra Ego Vegeta) | 4 |

## 7. Trạng thái (9)

| Khối | Tác dụng | Tướng | Đợt |
|---|---|---|---|
| `Stun` | Không làm được gì | khoảng 39 | 1 |
| `Silence` | Không dùng được skill | 5 | 1 |
| `Invincible` | Miễn mọi sát thương, hoặc chỉ vật lý/phép | khoảng 12 | 2 |
| `Root` | Không di chuyển được | khoảng 8 | 3 |
| `Taunt` | Ép địch đánh mình | 6 | 3 |
| `Stealth` | Không bị chọn làm mục tiêu | 3 | 3 |
| `Fear` | Bỏ chạy, không tấn công | 2 | 4 |
| `Banish` | Khoá hành động và không nhận sát thương | 2 (Turtle Hermit, Towa) | 4 |
| `BlockHit` | Chặn N đòn kế tiếp | 1 (SSJ4 Gogeta) | 4 |

## Không cần khối riêng

| Mô tả trong game | Ghép từ |
|---|---|
| Làm chậm, giảm công tốc, phá giáp, mù (giảm Chính xác), suy yếu | `StatModifier` âm |
| Dễ tổn thương, giảm sát thương nhận vào | `StatModifier` lên `DamageTaken` |
| Hút máu, phản đạn | Chỉ số `LifeSteal`, `Reflect`, xử lý trong công thức sát thương |
| Biến địch thành kẹo, bánh kem | `Stun` nếu có khoá + `DamageTaken` + đổi hình |
| Biến thân, Kaiouken, trạng thái Thần | Nhiều `StatModifier` + đổi hình |

## Chỉ số `UnitStats` phải có

`MaxHp`, `Attack`, `Defense`, `MagicResist`, `AttackSpeed`, `MoveSpeed`, `Crit`, `CritResist`, `Accuracy`, `Dodge`, `PhysicalPen`,
`MagicPen`, `LifeSteal`, `Reflect`, `DamageDealt`, `DamageTaken`, `CcResist`.

## Cơ chế riêng, viết code khi làm tới tướng đó

- `10034` Gotenks: mỗi skill kèm một tiểu quỷ nổ với hiệu ứng khác nhau.
- `10040` Vegito: 3 giây miễn phép, 3 giây sau kháng ma -100%, lặp lại.
- `10044` Super Saiyan 4 Goku: mọi skill và đòn thường đều kèm dịch chuyển.
- `10058` Goku Black Rose: thay đòn đánh thường trong 30 giây.
- `10059` Hit: phân thân có skill riêng, bản thể mạnh lên theo số phân thân.
- `10065` Jiren: bức tường khí chặn và phản đòn.
- `10071` Kefla: mạnh lên theo % máu đã mất.

## 4 tướng 3 sao cần gì

| Tướng | Skill chủ động | Nội tại (đều là `Always` + `StatModifier`) |
|---|---|---|
| Oolong | `AllEnemies` + `Damage` 140% phép + `Silence` 2s | `DamageDealt` +10%, `DamageTaken` -10% và -20%, `CritResist` +10% |
| Puar | `Rect` + `Damage` 180% phép | `DamageDealt` +10%, `DamageTaken` -10%, `AttackSpeed` +20%, `Crit` +10% |
| Lunch | `Projectile` + `CircleTarget` + `Damage` 180% vật lý | `DamageDealt` +10%, `MoveSpeed` +10%, `AttackSpeed` +20%, `PhysicalPen` +10 |
| Weak Man | `Single` + `Damage` 250% vật lý + `Stun` 3s | `DamageDealt` +10%, `DamageTaken` -10%, `AttackSpeed` +20%, `Accuracy` +10% |

"Bạo Tẩu" của Lunch ghi "khi cuồng nộ", game không giải thích cuồng nộ là gì; bảng trên tạm coi là luôn có.

## Lưu ý khi nhập data

- `passive: 1` không có nghĩa là nội tại: nhiều skill buff chủ động cũng mang cờ này (Piccolo "Thiền định", Recoome "Phòng thủ").
  Dấu hiệu gần đúng: nội tại thật thường không có dòng trong `heroSkills`; có ngoại lệ như "Babi bất tử".
- `mv.tp` không khớp mô tả: demo hiểu `tp: 2` là ra sau lưng, nhưng nhiều skill `tp: 2` lại ghi "đến trước mặt"
  (Super Saiyan Goku, Beerus, Jiren). Lấy theo mô tả.
- Nhiều mô tả chỉ ghi "một thời gian", "giảm mạnh", "một lúc", không có số: phải tự đặt.
- Một số câu có thể dịch sai, ví dụ Vegeta "Saiyan cao ngạo" ghi bị đánh thì tăng sát thương nhận vào.
- Không có dữ liệu hồi chiêu và lượng nộ tối đa.
