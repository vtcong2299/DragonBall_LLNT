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

        // kiểu đánh của tướng, quái
        public enum AttackType
        {
            Melee = 0,              // cận chiến
            Ranged = 1,             // tầm xa
        }

        // chỉ số của đơn vị trong trận
        public enum StatType
        {
            None = 0,
            MaxHp = 1,              // máu tối đa
            Attack = 2,             // công
            Defense = 3,            // hộ giáp
            MagicResist = 4,        // kháng ma
            AttackSpeed = 5,        // công tốc, 100 là chuẩn
            MoveSpeed = 6,          // di tốc
            Crit = 7,               // tỉ lệ bạo kích
            CritResist = 8,         // kháng bạo
            Accuracy = 9,           // chính xác
            Dodge = 10,             // né tránh
            PhysicalPen = 11,       // xuyên vật lý
            MagicPen = 12,          // xuyên ma pháp
            LifeSteal = 13,         // hút máu
            Reflect = 14,           // phản đạn
            DamageDealt = 15,       // sát thương gây ra
            DamageTaken = 16,       // sát thương nhận vào
            CcResist = 17,          // kháng khống chế
        }

        // cách cộng chỉ số
        public enum ModType
        {
            Flat = 0,               // cộng thẳng
            Percent = 1,            // nhân theo %, 0.1 = 10%
        }

        // lúc skill được kích hoạt
        public enum TriggerType
        {
            BasicAttack = 0,        // đánh thường
            Active = 1,             // chủ động, dùng nộ hoặc hồi chiêu
            Always = 2,             // từ đầu trận
            OnAttack = 3,           // mỗi N đòn đánh
            OnDamaged = 4,          // mỗi N lần bị đánh
            Periodic = 5,           // lặp theo giây
            HpBelow = 6,            // máu dưới ngưỡng
            OnSkillCast = 7,        // mỗi lần tung skill
            OnDeath = 8,            // khi chết
            SameAsSkill = 9,        // chỉ dùng cho hiệu ứng: chạy cùng lúc với skill
        }

        // cách chọn mục tiêu
        public enum TargetType
        {
            Current = 0,            // địch đang đánh
            Self = 1,               // bản thân
            Random = 2,             // ngẫu nhiên
            LowestHp = 3,           // máu thấp nhất
            HighestHp = 4,          // máu cao nhất
            HighestRage = 5,        // nộ cao nhất
        }

        // vùng trúng của skill
        public enum AreaType
        {
            Single = 0,             // một mục tiêu
            Rect = 1,               // đường thẳng
            CircleTarget = 2,       // tròn quanh mục tiêu
            AllEnemies = 3,         // toàn bộ địch
            AllAllies = 4,          // toàn bộ đồng đội
            CircleSelf = 5,         // tròn quanh bản thân
            Sector = 6,             // hình quạt
        }

        // cách tiếp cận mục tiêu
        public enum ApproachType
        {
            Walk = 0,               // đi tới tầm đánh
            Teleport = 1,           // dịch chuyển
            Dash = 2,               // lao tới
            None = 3,               // đứng yên tại chỗ
        }

        // cách ra đòn
        public enum DeliveryType
        {
            Instant = 0,            // trúng theo mốc animation
            Projectile = 1,         // đạn bay
            MultiHit = 2,           // nhiều nhịp
            Bounce = 3,             // nảy qua nhiều địch
        }

        // loại hiệu ứng, mỗi loại ứng với một class con của SkillEffect
        public enum EffectType
        {
            None = 0,
            Damage = 1,             // gây sát thương
            StatModifier = 2,       // tăng giảm chỉ số
            ApplyStatus = 3,        // gắn trạng thái
            Heal = 4,               // hồi máu
            Shield = 5,             // tạo khiên
            Knockback = 6,          // đẩy lùi
            Lift = 7,               // hất tung
            ChangeRage = 8,         // cộng trừ nộ
            DamageOverTime = 9,     // sát thương theo giây
            SelfCost = 10,          // trừ máu bản thân
            Aura = 11,              // hào quang bám theo người
            Zone = 12,              // vùng đứng yên trên sân
            Summon = 13,            // triệu hồi
            Revive = 14,            // hồi sinh
            Execute = 15,           // kết liễu
            Dispel = 16,            // xoá buff địch
        }

        // đối tượng nhận hiệu ứng
        public enum ApplyTo
        {
            HitTargets = 0,         // đơn vị bị trúng
            Caster = 1,             // người tung
            Allies = 2,             // cả đội
        }

        // loại sát thương
        public enum DamageType
        {
            None = 0,
            Physical = 1,           // vật lý
            Magic = 2,              // phép
        }

        // gốc để nhân với giá trị hiệu ứng
        public enum ValueBase
        {
            None = 0,               // dùng thẳng giá trị
            Attack = 1,             // công của người tung
            CasterMaxHp = 2,        // máu tối đa người tung
            TargetMaxHp = 3,        // máu tối đa mục tiêu
        }

        // trạng thái gắn lên đơn vị
        public enum StatusType
        {
            None = 0,
            Stun = 1,               // choáng
            Silence = 2,            // câm lặng
            Invincible = 3,         // miễn sát thương
            Root = 4,               // trói chân
            Taunt = 5,              // khiêu khích
            Stealth = 6,            // tàng hình
            Fear = 7,               // hoảng sợ
            Banish = 8,             // khoá và miễn sát thương
            BlockHit = 9,           // chặn N đòn
        }

        // ô trang bị, số trùng part trong data gốc
        public enum EquipPart
        {
            Weapon = 0,             // vũ khí
            Head = 1,               // mũ
            Body = 2,               // áo
            Gloves = 3,             // găng
            Shoes = 4,              // giày
            Pants = 5,              // quần
        }

        // loại vật phẩm
        public enum ItemType
        {
            None = 0,
            Currency = 1,           // tiền tệ, thể lực
            HeroExp = 2,            // tăng EXP tướng
            Stamina = 3,            // hồi thể lực
            AscendCard = 4,         // thẻ tiến giai
            HeroFragment = 5,       // mảnh tướng
            Ticket = 6,             // vé triệu hồi
        }
    }
}
