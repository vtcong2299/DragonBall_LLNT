# Chỉ số tướng (đọc từ data demo)

Nguồn: `Assets/_DragonBallDemo/Art/catalog.json`, `skills.json`, `Art/UI/Layouts/*.json` và code demo. Tra ngày 2027-01-02.

Mức chắc chắn: ✅ data hoặc code nói rõ, 🔶 suy ra từ tên gọi, số liệu hoặc mô tả skill.

Demo không có công thức chiến đấu. Code demo chỉ dùng `move` để tính (`SkillStage.cs`); các chỉ số gốc còn lại chỉ để hiển thị,
lọc hoặc tô màu.

## Chỉ số gốc

Khoảng giá trị tính trên 89 tướng thường (loại ID từ 90000 trở lên và `10045` "Stay tuned").

| Trường | Tên | Khoảng | Chức năng | Mức |
|---|---|---|---|---|
| `hp` | HP / Sinh mệnh | 500-18030 | Lượng máu; một số khiên và hồi máu tính theo % HP tối đa | ✅ |
| `atk` | Công | 25-998 | Gốc tính sát thương: Công × % của skill | ✅ |
| `def` | Thủ / Hộ giáp | 0-85 | Giảm sát thương vật lý nhận vào | 🔶 |
| `intel` | Tư chất | 10-45 | Chủ yếu để hiển thị, đại diện đại khái cho sức mạnh tướng | ✅ user xác nhận 2027-01-02 |
| `move` | Di tốc | 180-550 | Tốc độ chạy | ✅ |
| `aspd` | Công tốc | 95-150 | Tốc độ ra đòn; 100 có vẻ là mức chuẩn | ✅ (mức chuẩn 🔶) |
| `star` | Số sao | 3-7 | Bậc phẩm chất, quyết định màu | ✅ |
| `atkType` | Kiểu đánh | 0 / 1 | 0 là cận chiến, 1 là tầm xa; không phải vật lý/phép | ✅ |

`intel`: `PanelDetail.cs` của demo ghi nhãn "Trí lực", nhưng trong layout màn tướng (`yingxiong_xiangqing.json`,
`zhujiemian_hero.json`) ô số `roleIntelligence` nằm cạnh nhãn "Tư chất".

| Sao | 3 | 4 | 5 | 6 | 7 |
|---|---|---|---|---|---|
| `intel` | 10 | 15 | 20-24 | 26-29 | 30-45 |
| Màu | Xanh dương `#4aa3ff` | Tím `#b77cff` | Cam `#ff9f3a` | Đỏ `#ff5a5a` | Vàng `#ffd23f` |

Màu lấy từ `StarHex` trong `PanelDetail.cs` của demo, chưa đối chiếu với sprite khung tướng trong `_GameBase`.

## Chỉ số phụ

Không có trường riêng trong data tướng, chỉ nằm trong mô tả phù văn, bộ trang bị và skill.

| Tên | Chức năng | Mức |
|---|---|---|
| Bạo kích | Tỉ lệ ra đòn chí mạng | ✅ |
| Kháng bạo (Dẻo) | Giảm tỉ lệ bị chí mạng | 🔶 |
| Chính xác (Trúng) | Tăng tỉ lệ đánh trúng | 🔶 |
| Né tránh | Tỉ lệ né đòn | 🔶 |
| Kháng ma | Giảm sát thương phép | 🔶 |
| Xuyên vật lý | Bỏ qua một phần Hộ giáp | 🔶 |
| Xuyên ma pháp | Bỏ qua một phần Kháng ma | 🔶 |
| Hút máu | Hồi HP theo % sát thương gây ra | 🔶 |
| Phản đạn | Trả lại % sát thương nhận vào | ✅ |
| Kháng khống chế | Chống choáng và các khống chế khác | 🔶 |

- Trang bị lẻ chỉ cộng Công và HP. Phù văn và hiệu ứng bộ cũng có thể cộng Hộ giáp; hiệu ứng bộ còn cộng Công tốc và Di tốc.
- Chỉ có trong trận, qua skill: Nộ khí, khiên, giảm sát thương nhận vào, tăng sát thương gây ra. Nộ khí có lẽ để tung tuyệt kỹ,
  nhưng data không nói rõ.

## Lưu ý khi dùng data

- Chưa có, phải tự thiết kế: công thức sát thương, công thức giáp, tỉ lệ tối đa, mức tăng theo cấp.
- Tên gọi lẫn lộn: Giáp/Hộ giáp/Thủ, Dẻo/Kháng bạo, Trúng/Chính xác. Đơn vị cũng lẫn: phù văn ghi `+7`, bộ trang bị ghi `+6%`.
- `atkType` của vài tướng lệch với mô tả, ví dụ `10039`, `10040` ghi cận chiến nhưng mô tả là tầm xa.
- ID `900xx` là tướng hướng dẫn, phân thân, quái triệu hồi và biến thể đặc biệt: loại ra khi làm danh sách tướng hoặc gacha.
- Tướng 3 sao thật sự chỉ có 4: `10023` Oolong, `10024` Puar, `10025` Lunch, `10028` Weak Man.
