namespace DragonBall
{
    // nơi khai báo enum dùng chung của game, gọi qua EnumCollection.<TênEnum>
    // enum có lưu vào prefab, asset hoặc save: ghi rõ giá trị số, không đổi số của giá trị cũ
    public class EnumCollection
    {
        // map chiến đấu; chú thích (ảnh xxxx) = tên ảnh gốc trong _DragonBallDemo/Art/Maps
        public enum MapType
        {
            CapsuleHouse = 0,       // sân cỏ nhà Capsule (ảnh 1000)
            Seaside = 1,            // bãi cỏ ven biển, phi thuyền (ảnh 1001)
            WhiteRocks = 2,         // cột đá trắng, tàu Saiyan (ảnh 1003)
            Tournament = 3,         // võ đài Đại hội Võ thuật (ảnh 1004)
            Meadow = 4,             // đồng cỏ vàng, nhà tròn (ảnh 1005)
            Palace = 5,             // sân gạch cung điện (ảnh 1006)
            KingKaiPlanet = 6,      // hành tinh Giới Vương, trời hồng (ảnh 1007)
            RuinedCity = 7,         // thành phố đổ nát (ảnh 1008)
            Desert = 8,             // sa mạc, hố thiên thạch (ảnh 1009)
            Namek = 9,              // Namek nước xanh (ảnh 1010)
            CityStreet = 10,        // đường phố, đường chạy (ảnh 1011)
            UnderwaterPalace = 11,  // cung điện dưới nước, đồng hồ cát (ảnh 1012)
            CellArena = 12,         // võ đài Cell Games (ảnh 1013)
            Spaceship = 13,         // phòng tàu vũ trụ (ảnh 1014)
            Wasteland = 14,         // đất nứt, trời tím (ảnh 1015)
            BuuBelly = 15,          // bên trong bụng Buu (ảnh 1016)
        }
    }
}
