using System.Collections.Generic;
using UnityEngine;
using Vtcong.Core;

namespace DragonBall
{
    public class UIManager : UIManagerSingleton<UIManager>
    {
        [Header("Login")]
        public PanelLogin panelLogin;
        public PanelRegister panelRegister;
        public PanelChangePassword panelChangePassword;
        public PanelSelectServer panelSelectServer;
        public PanelLoading panelLoading;

        [Header("Lobby")]
        public PanelLobby panelLobby;
        public PanelProfile panelProfile;
        public PanelChangeAvatar panelChangeAvatar;
        public PanelAvatarFrame panelAvatarFrame;
        public PanelRename panelRename;
        public PanelGiftCode panelGiftCode;
        public PanelSetting panelSetting;
        public PanelSupport panelSupport;
        public PanelPowerRating panelPowerRating;
        public PanelPlayerTeamInfo panelPlayerTeamInfo;
        public PanelNotice panelNotice;
        public PanelAssistant panelAssistant;
        public PanelChat panelChat;
        public PanelMail panelMail;
        public PanelMailDetail panelMailDetail;
        public PanelQuest panelQuest;
        public PanelActivityReward panelActivityReward;
        public PanelRefillStamina panelRefillStamina;
        public PanelTeamLevelUp panelTeamLevelUp;
        public PanelUnlockFeature panelUnlockFeature;
        public PanelTutorialDialog panelTutorialDialog;
        public PanelTutorial panelTutorial;

        [Header("Hero")]
        public PanelHeroList panelHeroList;
        public PanelHeroTeam panelHeroTeam;
        public PanelHeroDetail panelHeroDetail;
        public PanelViewPlayerTeam panelViewPlayerTeam;
        public PanelHeroLevelUp panelHeroLevelUp;
        public PanelHeroAscend panelHeroAscend;
        public PanelHeroAscendSuccess panelHeroAscendSuccess;
        public PanelHeroRebirth panelHeroRebirth;
        public PanelHeroRebirthSuccess panelHeroRebirthSuccess;
        public PanelHeroPartner panelHeroPartner;
        public PanelPositionTraining panelPositionTraining;
        public PanelTrainingRoom panelTrainingRoom;
        public PanelHeroPersonality panelHeroPersonality;
        public PanelRefreshPersonality panelRefreshPersonality;
        public PanelPersonalityExp panelPersonalityExp;
        public PanelSkillUnlock panelSkillUnlock;
        public PanelSkillDescription panelSkillDescription;
        public PanelHeroExchange panelHeroExchange;
        public PanelHeroCollection panelHeroCollection;
        public PanelHeroSource panelHeroSource;
        public PanelSelectPrayHero panelSelectPrayHero;

        [Header("Bag")]
        public PanelBag panelBag;
        public PanelEquipmentUpgrade panelEquipmentUpgrade;
        public PanelFurnace panelFurnace;
        public PanelFurnaceSelectMaterial panelFurnaceSelectMaterial;
        public PanelSellItem panelSellItem;
        public PanelItemDetail panelItemDetail;
        public PanelRune panelRune;
        public PanelRuneExp panelRuneExp;
        public PanelCrystal panelCrystal;
        public PanelSelectCrystal panelSelectCrystal;
        public PanelFilterCrystal panelFilterCrystal;
        public PanelCrystalBatchGather panelCrystalBatchGather;
        public PanelCrystalInfuseResult panelCrystalInfuseResult;

        [Header("Summon")]
        public PanelSummon panelSummon;
        public PanelSummonResult panelSummonResult;
        public PanelNewHero panelNewHero;
        public PanelExchangeGold panelExchangeGold;

        [Header("Shop")]
        public PanelRecharge panelRecharge;
        public PanelVipPrivilege panelVipPrivilege;
        public PanelVipGift panelVipGift;
        public PanelShop panelShop;
        public PanelBuyItem panelBuyItem;
        public PanelSuperGift panelSuperGift;
        public PanelRechargeGift panelRechargeGift;
        public PanelFirstRecharge panelFirstRecharge;

        [Header("Battle")]
        public PanelChapter panelChapter;
        public PanelStage panelStage;
        public PanelStarChest panelStarChest;
        public PanelBattle panelBattle;
        public PanelStageObjective panelStageObjective;
        public PanelBattleDialog panelBattleDialog;
        public PanelPause panelPause;
        public PanelBattleWin panelBattleWin;
        public PanelBattleLose panelBattleLose;
        public PanelDamageStatistic panelDamageStatistic;
        public PanelSweepResult panelSweepResult;

        [Header("Dungeon")]
        public PanelDungeon panelDungeon;
        public PanelTimeChamber panelTimeChamber;
        public PanelSelectDifficulty panelSelectDifficulty;
        public PanelBabidiShip panelBabidiShip;
        public PanelKarinTower panelKarinTower;
        public PanelKarinDifficulty panelKarinDifficulty;
        public PanelKarinBuff panelKarinBuff;
        public PanelKarinChest panelKarinChest;
        public PanelKarinRanking panelKarinRanking;
        public PanelKarinSweep panelKarinSweep;
        public PanelRedRibbonFortress panelRedRibbonFortress;
        public PanelStrongholdDetail panelStrongholdDetail;
        public PanelStrongholdHistory panelStrongholdHistory;
        public PanelWorldBoss panelWorldBoss;
        public PanelWorldBossHistory panelWorldBossHistory;
        public PanelHeroPalace panelHeroPalace;
        public PanelHeroPalaceDifficulty panelHeroPalaceDifficulty;
        public PanelCloudAdventure panelCloudAdventure;
        public PanelAdventureItemFound panelAdventureItemFound;
        public PanelQuickAdventure panelQuickAdventure;
        public PanelPlanetExplore panelPlanetExplore;
        public PanelPlanetGuard panelPlanetGuard;
        public PanelAndroidLab panelAndroidLab;
        public PanelAndroidRemodel panelAndroidRemodel;

        [Header("Arena")]
        public PanelMartialTournament panelMartialTournament;
        public PanelRule panelRule;
        public PanelTournamentHighlight panelTournamentHighlight;
        public PanelRanking panelRanking;
        public PanelRankReward panelRankReward;
        public PanelTournamentHistory panelTournamentHistory;
        public PanelUniverseTournament panelUniverseTournament;
        public PanelUniverseWarrior panelUniverseWarrior;
        public PanelStrongestFighter panelStrongestFighter;
        public PanelFighterPrediction panelFighterPrediction;
        public PanelFighterRanking panelFighterRanking;
        public PanelFighterRecord panelFighterRecord;

        [Header("PowerTournament")]
        public PanelPowerTournament panelPowerTournament;
        public PanelPowerFormation panelPowerFormation;
        public PanelPowerSelectHero panelPowerSelectHero;
        public PanelPowerCheer panelPowerCheer;
        public PanelPowerMode panelPowerMode;
        public PanelPowerOpponentFormation panelPowerOpponentFormation;
        public PanelPowerFormationDetail panelPowerFormationDetail;
        public PanelPowerBattle panelPowerBattle;
        public PanelPowerBattleResult panelPowerBattleResult;
        public PanelPowerDamageStatistic panelPowerDamageStatistic;
        public PanelPowerHistory panelPowerHistory;
        public PanelPowerReward panelPowerReward;
        public PanelPowerGlory panelPowerGlory;
        public PanelPowerDefenseFormation panelPowerDefenseFormation;
        public PanelPowerRankUp panelPowerRankUp;
        public PanelPowerDeclaration panelPowerDeclaration;

        [Header("Guild")]
        public PanelGuild panelGuild;
        public PanelGuildJoin panelGuildJoin;
        public PanelGuildDetail panelGuildDetail;
        public PanelGuildSelectFighter panelGuildSelectFighter;
        public PanelGuildManage panelGuildManage;
        public PanelGuildMemberManage panelGuildMemberManage;
        public PanelGuildMemberAction panelGuildMemberAction;
        public PanelGuildApproval panelGuildApproval;
        public PanelGuildSetting panelGuildSetting;
        public PanelGuildEditNotice panelGuildEditNotice;
        public PanelGuildIcon panelGuildIcon;
        public PanelGuildLog panelGuildLog;
        public PanelGuildDonate panelGuildDonate;
        public PanelGuildAura panelGuildAura;
        public PanelGuildAuraExp panelGuildAuraExp;
        public PanelGuildRanking panelGuildRanking;
        public PanelStarWar panelStarWar;
        public PanelStarWarTime panelStarWarTime;
        public PanelStarWarCityAura panelStarWarCityAura;
        public PanelStarWarPlanet panelStarWarPlanet;
        public PanelStarWarDamageRanking panelStarWarDamageRanking;
        public PanelGuildWar panelGuildWar;
        public PanelGuildWarRegister panelGuildWarRegister;
        public PanelGuildWarQualifier panelGuildWarQualifier;
        public PanelGuildWarScore panelGuildWarScore;
        public PanelGuildWarReward panelGuildWarReward;
        public PanelGuildWarBracket panelGuildWarBracket;
        public PanelGuildWarFinal panelGuildWarFinal;

        [Header("Friend")]
        public PanelFriend panelFriend;
        public PanelFriendDetail panelFriendDetail;
        public PanelFriendAddMessage panelFriendAddMessage;
        public PanelFriendDelete panelFriendDelete;
        public PanelFriendUnblock panelFriendUnblock;
        public PanelFriendQuote panelFriendQuote;
        public PanelPlayerMenu panelPlayerMenu;
        public PanelFriendSearchSuggest panelFriendSearchSuggest;
        public PanelGiftShard panelGiftShard;
        public PanelRequestShard panelRequestShard;
        public PanelGiftShardConfirm panelGiftShardConfirm;
        public PanelFriendSupport panelFriendSupport;
        public PanelBestFriend panelBestFriend;
        public PanelBestFriendApproval panelBestFriendApproval;

        [Header("Event")]
        public PanelEventCenter panelEventCenter;
        public PanelSevenDayFestival panelSevenDayFestival;
        public PanelDragonSoul panelDragonSoul;
        public PanelSaiyanLegend panelSaiyanLegend;
        public PanelSaiyanReward panelSaiyanReward;
        public PanelSaiyanReceiveHero panelSaiyanReceiveHero;
        public PanelTimeRealm panelTimeRealm;
        public PanelTimeRealmMission panelTimeRealmMission;
        public PanelTimeRealmSelectHero panelTimeRealmSelectHero;
        public PanelTimeRealmAttribute panelTimeRealmAttribute;
        public PanelTimeRealmReward panelTimeRealmReward;
        public PanelLimitedTeammate panelLimitedTeammate;
        public PanelLimitedTeammateRanking panelLimitedTeammateRanking;
        public PanelSuperSale panelSuperSale;
        public PanelLimitedActivity panelLimitedActivity;
        public PanelDoubleWheel panelDoubleWheel;
        public PanelGoldFortune panelGoldFortune;
        public PanelRateApp panelRateApp;
        public PanelReward panelReward;

        [Header("MiniGame")]
        public PanelPlayground panelPlayground;
        public PanelPoker panelPoker;
        public PanelPokerResult panelPokerResult;
        public PanelPokerPayout panelPokerPayout;
        public PanelDice panelDice;
        public PanelDiceBet panelDiceBet;
        public PanelDiceResult panelDiceResult;
        public PanelPetRace panelPetRace;
        public PanelPetRaceBet panelPetRaceBet;
        public PanelPetRaceOdds panelPetRaceOdds;
        public PanelPetRaceRanking panelPetRaceRanking;
        public PanelPetRaceResult panelPetRaceResult;
        public PanelScratchTheme panelScratchTheme;
        public PanelScratch panelScratch;
        public PanelQuiz panelQuiz;
        public PanelQuizRanking panelQuizRanking;

        [Header("Hatchery")]
        public PanelHatchery panelHatchery;
        public PanelHatchIncense panelHatchIncense;
        public PanelHatchItem panelHatchItem;
        public PanelHatchDecoration panelHatchDecoration;
        public PanelHatchPlaceDecoration panelHatchPlaceDecoration;
        public PanelHatchDescendant panelHatchDescendant;
        public PanelHatchSuccess panelHatchSuccess;
        public PanelHatchSellDecoration panelHatchSellDecoration;

        [Header("All")]
        public List<PanelBase> panelList = new List<PanelBase>();

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (!panelLogin) panelLogin = GetComponentInChildren<PanelLogin>(true);
            if (!panelRegister) panelRegister = GetComponentInChildren<PanelRegister>(true);
            if (!panelChangePassword) panelChangePassword = GetComponentInChildren<PanelChangePassword>(true);
            if (!panelSelectServer) panelSelectServer = GetComponentInChildren<PanelSelectServer>(true);
            if (!panelLoading) panelLoading = GetComponentInChildren<PanelLoading>(true);

            if (!panelLobby) panelLobby = GetComponentInChildren<PanelLobby>(true);
            if (!panelProfile) panelProfile = GetComponentInChildren<PanelProfile>(true);
            if (!panelChangeAvatar) panelChangeAvatar = GetComponentInChildren<PanelChangeAvatar>(true);
            if (!panelAvatarFrame) panelAvatarFrame = GetComponentInChildren<PanelAvatarFrame>(true);
            if (!panelRename) panelRename = GetComponentInChildren<PanelRename>(true);
            if (!panelGiftCode) panelGiftCode = GetComponentInChildren<PanelGiftCode>(true);
            if (!panelSetting) panelSetting = GetComponentInChildren<PanelSetting>(true);
            if (!panelSupport) panelSupport = GetComponentInChildren<PanelSupport>(true);
            if (!panelPowerRating) panelPowerRating = GetComponentInChildren<PanelPowerRating>(true);
            if (!panelPlayerTeamInfo) panelPlayerTeamInfo = GetComponentInChildren<PanelPlayerTeamInfo>(true);
            if (!panelNotice) panelNotice = GetComponentInChildren<PanelNotice>(true);
            if (!panelAssistant) panelAssistant = GetComponentInChildren<PanelAssistant>(true);
            if (!panelChat) panelChat = GetComponentInChildren<PanelChat>(true);
            if (!panelMail) panelMail = GetComponentInChildren<PanelMail>(true);
            if (!panelMailDetail) panelMailDetail = GetComponentInChildren<PanelMailDetail>(true);
            if (!panelQuest) panelQuest = GetComponentInChildren<PanelQuest>(true);
            if (!panelActivityReward) panelActivityReward = GetComponentInChildren<PanelActivityReward>(true);
            if (!panelRefillStamina) panelRefillStamina = GetComponentInChildren<PanelRefillStamina>(true);
            if (!panelTeamLevelUp) panelTeamLevelUp = GetComponentInChildren<PanelTeamLevelUp>(true);
            if (!panelUnlockFeature) panelUnlockFeature = GetComponentInChildren<PanelUnlockFeature>(true);
            if (!panelTutorialDialog) panelTutorialDialog = GetComponentInChildren<PanelTutorialDialog>(true);
            if (!panelTutorial) panelTutorial = GetComponentInChildren<PanelTutorial>(true);

            if (!panelHeroList) panelHeroList = GetComponentInChildren<PanelHeroList>(true);
            if (!panelHeroTeam) panelHeroTeam = GetComponentInChildren<PanelHeroTeam>(true);
            if (!panelHeroDetail) panelHeroDetail = GetComponentInChildren<PanelHeroDetail>(true);
            if (!panelViewPlayerTeam) panelViewPlayerTeam = GetComponentInChildren<PanelViewPlayerTeam>(true);
            if (!panelHeroLevelUp) panelHeroLevelUp = GetComponentInChildren<PanelHeroLevelUp>(true);
            if (!panelHeroAscend) panelHeroAscend = GetComponentInChildren<PanelHeroAscend>(true);
            if (!panelHeroAscendSuccess) panelHeroAscendSuccess = GetComponentInChildren<PanelHeroAscendSuccess>(true);
            if (!panelHeroRebirth) panelHeroRebirth = GetComponentInChildren<PanelHeroRebirth>(true);
            if (!panelHeroRebirthSuccess) panelHeroRebirthSuccess = GetComponentInChildren<PanelHeroRebirthSuccess>(true);
            if (!panelHeroPartner) panelHeroPartner = GetComponentInChildren<PanelHeroPartner>(true);
            if (!panelPositionTraining) panelPositionTraining = GetComponentInChildren<PanelPositionTraining>(true);
            if (!panelTrainingRoom) panelTrainingRoom = GetComponentInChildren<PanelTrainingRoom>(true);
            if (!panelHeroPersonality) panelHeroPersonality = GetComponentInChildren<PanelHeroPersonality>(true);
            if (!panelRefreshPersonality) panelRefreshPersonality = GetComponentInChildren<PanelRefreshPersonality>(true);
            if (!panelPersonalityExp) panelPersonalityExp = GetComponentInChildren<PanelPersonalityExp>(true);
            if (!panelSkillUnlock) panelSkillUnlock = GetComponentInChildren<PanelSkillUnlock>(true);
            if (!panelSkillDescription) panelSkillDescription = GetComponentInChildren<PanelSkillDescription>(true);
            if (!panelHeroExchange) panelHeroExchange = GetComponentInChildren<PanelHeroExchange>(true);
            if (!panelHeroCollection) panelHeroCollection = GetComponentInChildren<PanelHeroCollection>(true);
            if (!panelHeroSource) panelHeroSource = GetComponentInChildren<PanelHeroSource>(true);
            if (!panelSelectPrayHero) panelSelectPrayHero = GetComponentInChildren<PanelSelectPrayHero>(true);

            if (!panelBag) panelBag = GetComponentInChildren<PanelBag>(true);
            if (!panelEquipmentUpgrade) panelEquipmentUpgrade = GetComponentInChildren<PanelEquipmentUpgrade>(true);
            if (!panelFurnace) panelFurnace = GetComponentInChildren<PanelFurnace>(true);
            if (!panelFurnaceSelectMaterial) panelFurnaceSelectMaterial = GetComponentInChildren<PanelFurnaceSelectMaterial>(true);
            if (!panelSellItem) panelSellItem = GetComponentInChildren<PanelSellItem>(true);
            if (!panelItemDetail) panelItemDetail = GetComponentInChildren<PanelItemDetail>(true);
            if (!panelRune) panelRune = GetComponentInChildren<PanelRune>(true);
            if (!panelRuneExp) panelRuneExp = GetComponentInChildren<PanelRuneExp>(true);
            if (!panelCrystal) panelCrystal = GetComponentInChildren<PanelCrystal>(true);
            if (!panelSelectCrystal) panelSelectCrystal = GetComponentInChildren<PanelSelectCrystal>(true);
            if (!panelFilterCrystal) panelFilterCrystal = GetComponentInChildren<PanelFilterCrystal>(true);
            if (!panelCrystalBatchGather) panelCrystalBatchGather = GetComponentInChildren<PanelCrystalBatchGather>(true);
            if (!panelCrystalInfuseResult) panelCrystalInfuseResult = GetComponentInChildren<PanelCrystalInfuseResult>(true);

            if (!panelSummon) panelSummon = GetComponentInChildren<PanelSummon>(true);
            if (!panelSummonResult) panelSummonResult = GetComponentInChildren<PanelSummonResult>(true);
            if (!panelNewHero) panelNewHero = GetComponentInChildren<PanelNewHero>(true);
            if (!panelExchangeGold) panelExchangeGold = GetComponentInChildren<PanelExchangeGold>(true);

            if (!panelRecharge) panelRecharge = GetComponentInChildren<PanelRecharge>(true);
            if (!panelVipPrivilege) panelVipPrivilege = GetComponentInChildren<PanelVipPrivilege>(true);
            if (!panelVipGift) panelVipGift = GetComponentInChildren<PanelVipGift>(true);
            if (!panelShop) panelShop = GetComponentInChildren<PanelShop>(true);
            if (!panelBuyItem) panelBuyItem = GetComponentInChildren<PanelBuyItem>(true);
            if (!panelSuperGift) panelSuperGift = GetComponentInChildren<PanelSuperGift>(true);
            if (!panelRechargeGift) panelRechargeGift = GetComponentInChildren<PanelRechargeGift>(true);
            if (!panelFirstRecharge) panelFirstRecharge = GetComponentInChildren<PanelFirstRecharge>(true);

            if (!panelChapter) panelChapter = GetComponentInChildren<PanelChapter>(true);
            if (!panelStage) panelStage = GetComponentInChildren<PanelStage>(true);
            if (!panelStarChest) panelStarChest = GetComponentInChildren<PanelStarChest>(true);
            if (!panelBattle) panelBattle = GetComponentInChildren<PanelBattle>(true);
            if (!panelStageObjective) panelStageObjective = GetComponentInChildren<PanelStageObjective>(true);
            if (!panelBattleDialog) panelBattleDialog = GetComponentInChildren<PanelBattleDialog>(true);
            if (!panelPause) panelPause = GetComponentInChildren<PanelPause>(true);
            if (!panelBattleWin) panelBattleWin = GetComponentInChildren<PanelBattleWin>(true);
            if (!panelBattleLose) panelBattleLose = GetComponentInChildren<PanelBattleLose>(true);
            if (!panelDamageStatistic) panelDamageStatistic = GetComponentInChildren<PanelDamageStatistic>(true);
            if (!panelSweepResult) panelSweepResult = GetComponentInChildren<PanelSweepResult>(true);

            if (!panelDungeon) panelDungeon = GetComponentInChildren<PanelDungeon>(true);
            if (!panelTimeChamber) panelTimeChamber = GetComponentInChildren<PanelTimeChamber>(true);
            if (!panelSelectDifficulty) panelSelectDifficulty = GetComponentInChildren<PanelSelectDifficulty>(true);
            if (!panelBabidiShip) panelBabidiShip = GetComponentInChildren<PanelBabidiShip>(true);
            if (!panelKarinTower) panelKarinTower = GetComponentInChildren<PanelKarinTower>(true);
            if (!panelKarinDifficulty) panelKarinDifficulty = GetComponentInChildren<PanelKarinDifficulty>(true);
            if (!panelKarinBuff) panelKarinBuff = GetComponentInChildren<PanelKarinBuff>(true);
            if (!panelKarinChest) panelKarinChest = GetComponentInChildren<PanelKarinChest>(true);
            if (!panelKarinRanking) panelKarinRanking = GetComponentInChildren<PanelKarinRanking>(true);
            if (!panelKarinSweep) panelKarinSweep = GetComponentInChildren<PanelKarinSweep>(true);
            if (!panelRedRibbonFortress) panelRedRibbonFortress = GetComponentInChildren<PanelRedRibbonFortress>(true);
            if (!panelStrongholdDetail) panelStrongholdDetail = GetComponentInChildren<PanelStrongholdDetail>(true);
            if (!panelStrongholdHistory) panelStrongholdHistory = GetComponentInChildren<PanelStrongholdHistory>(true);
            if (!panelWorldBoss) panelWorldBoss = GetComponentInChildren<PanelWorldBoss>(true);
            if (!panelWorldBossHistory) panelWorldBossHistory = GetComponentInChildren<PanelWorldBossHistory>(true);
            if (!panelHeroPalace) panelHeroPalace = GetComponentInChildren<PanelHeroPalace>(true);
            if (!panelHeroPalaceDifficulty) panelHeroPalaceDifficulty = GetComponentInChildren<PanelHeroPalaceDifficulty>(true);
            if (!panelCloudAdventure) panelCloudAdventure = GetComponentInChildren<PanelCloudAdventure>(true);
            if (!panelAdventureItemFound) panelAdventureItemFound = GetComponentInChildren<PanelAdventureItemFound>(true);
            if (!panelQuickAdventure) panelQuickAdventure = GetComponentInChildren<PanelQuickAdventure>(true);
            if (!panelPlanetExplore) panelPlanetExplore = GetComponentInChildren<PanelPlanetExplore>(true);
            if (!panelPlanetGuard) panelPlanetGuard = GetComponentInChildren<PanelPlanetGuard>(true);
            if (!panelAndroidLab) panelAndroidLab = GetComponentInChildren<PanelAndroidLab>(true);
            if (!panelAndroidRemodel) panelAndroidRemodel = GetComponentInChildren<PanelAndroidRemodel>(true);

            if (!panelMartialTournament) panelMartialTournament = GetComponentInChildren<PanelMartialTournament>(true);
            if (!panelRule) panelRule = GetComponentInChildren<PanelRule>(true);
            if (!panelTournamentHighlight) panelTournamentHighlight = GetComponentInChildren<PanelTournamentHighlight>(true);
            if (!panelRanking) panelRanking = GetComponentInChildren<PanelRanking>(true);
            if (!panelRankReward) panelRankReward = GetComponentInChildren<PanelRankReward>(true);
            if (!panelTournamentHistory) panelTournamentHistory = GetComponentInChildren<PanelTournamentHistory>(true);
            if (!panelUniverseTournament) panelUniverseTournament = GetComponentInChildren<PanelUniverseTournament>(true);
            if (!panelUniverseWarrior) panelUniverseWarrior = GetComponentInChildren<PanelUniverseWarrior>(true);
            if (!panelStrongestFighter) panelStrongestFighter = GetComponentInChildren<PanelStrongestFighter>(true);
            if (!panelFighterPrediction) panelFighterPrediction = GetComponentInChildren<PanelFighterPrediction>(true);
            if (!panelFighterRanking) panelFighterRanking = GetComponentInChildren<PanelFighterRanking>(true);
            if (!panelFighterRecord) panelFighterRecord = GetComponentInChildren<PanelFighterRecord>(true);

            if (!panelPowerTournament) panelPowerTournament = GetComponentInChildren<PanelPowerTournament>(true);
            if (!panelPowerFormation) panelPowerFormation = GetComponentInChildren<PanelPowerFormation>(true);
            if (!panelPowerSelectHero) panelPowerSelectHero = GetComponentInChildren<PanelPowerSelectHero>(true);
            if (!panelPowerCheer) panelPowerCheer = GetComponentInChildren<PanelPowerCheer>(true);
            if (!panelPowerMode) panelPowerMode = GetComponentInChildren<PanelPowerMode>(true);
            if (!panelPowerOpponentFormation) panelPowerOpponentFormation = GetComponentInChildren<PanelPowerOpponentFormation>(true);
            if (!panelPowerFormationDetail) panelPowerFormationDetail = GetComponentInChildren<PanelPowerFormationDetail>(true);
            if (!panelPowerBattle) panelPowerBattle = GetComponentInChildren<PanelPowerBattle>(true);
            if (!panelPowerBattleResult) panelPowerBattleResult = GetComponentInChildren<PanelPowerBattleResult>(true);
            if (!panelPowerDamageStatistic) panelPowerDamageStatistic = GetComponentInChildren<PanelPowerDamageStatistic>(true);
            if (!panelPowerHistory) panelPowerHistory = GetComponentInChildren<PanelPowerHistory>(true);
            if (!panelPowerReward) panelPowerReward = GetComponentInChildren<PanelPowerReward>(true);
            if (!panelPowerGlory) panelPowerGlory = GetComponentInChildren<PanelPowerGlory>(true);
            if (!panelPowerDefenseFormation) panelPowerDefenseFormation = GetComponentInChildren<PanelPowerDefenseFormation>(true);
            if (!panelPowerRankUp) panelPowerRankUp = GetComponentInChildren<PanelPowerRankUp>(true);
            if (!panelPowerDeclaration) panelPowerDeclaration = GetComponentInChildren<PanelPowerDeclaration>(true);

            if (!panelGuild) panelGuild = GetComponentInChildren<PanelGuild>(true);
            if (!panelGuildJoin) panelGuildJoin = GetComponentInChildren<PanelGuildJoin>(true);
            if (!panelGuildDetail) panelGuildDetail = GetComponentInChildren<PanelGuildDetail>(true);
            if (!panelGuildSelectFighter) panelGuildSelectFighter = GetComponentInChildren<PanelGuildSelectFighter>(true);
            if (!panelGuildManage) panelGuildManage = GetComponentInChildren<PanelGuildManage>(true);
            if (!panelGuildMemberManage) panelGuildMemberManage = GetComponentInChildren<PanelGuildMemberManage>(true);
            if (!panelGuildMemberAction) panelGuildMemberAction = GetComponentInChildren<PanelGuildMemberAction>(true);
            if (!panelGuildApproval) panelGuildApproval = GetComponentInChildren<PanelGuildApproval>(true);
            if (!panelGuildSetting) panelGuildSetting = GetComponentInChildren<PanelGuildSetting>(true);
            if (!panelGuildEditNotice) panelGuildEditNotice = GetComponentInChildren<PanelGuildEditNotice>(true);
            if (!panelGuildIcon) panelGuildIcon = GetComponentInChildren<PanelGuildIcon>(true);
            if (!panelGuildLog) panelGuildLog = GetComponentInChildren<PanelGuildLog>(true);
            if (!panelGuildDonate) panelGuildDonate = GetComponentInChildren<PanelGuildDonate>(true);
            if (!panelGuildAura) panelGuildAura = GetComponentInChildren<PanelGuildAura>(true);
            if (!panelGuildAuraExp) panelGuildAuraExp = GetComponentInChildren<PanelGuildAuraExp>(true);
            if (!panelGuildRanking) panelGuildRanking = GetComponentInChildren<PanelGuildRanking>(true);
            if (!panelStarWar) panelStarWar = GetComponentInChildren<PanelStarWar>(true);
            if (!panelStarWarTime) panelStarWarTime = GetComponentInChildren<PanelStarWarTime>(true);
            if (!panelStarWarCityAura) panelStarWarCityAura = GetComponentInChildren<PanelStarWarCityAura>(true);
            if (!panelStarWarPlanet) panelStarWarPlanet = GetComponentInChildren<PanelStarWarPlanet>(true);
            if (!panelStarWarDamageRanking) panelStarWarDamageRanking = GetComponentInChildren<PanelStarWarDamageRanking>(true);
            if (!panelGuildWar) panelGuildWar = GetComponentInChildren<PanelGuildWar>(true);
            if (!panelGuildWarRegister) panelGuildWarRegister = GetComponentInChildren<PanelGuildWarRegister>(true);
            if (!panelGuildWarQualifier) panelGuildWarQualifier = GetComponentInChildren<PanelGuildWarQualifier>(true);
            if (!panelGuildWarScore) panelGuildWarScore = GetComponentInChildren<PanelGuildWarScore>(true);
            if (!panelGuildWarReward) panelGuildWarReward = GetComponentInChildren<PanelGuildWarReward>(true);
            if (!panelGuildWarBracket) panelGuildWarBracket = GetComponentInChildren<PanelGuildWarBracket>(true);
            if (!panelGuildWarFinal) panelGuildWarFinal = GetComponentInChildren<PanelGuildWarFinal>(true);

            if (!panelFriend) panelFriend = GetComponentInChildren<PanelFriend>(true);
            if (!panelFriendDetail) panelFriendDetail = GetComponentInChildren<PanelFriendDetail>(true);
            if (!panelFriendAddMessage) panelFriendAddMessage = GetComponentInChildren<PanelFriendAddMessage>(true);
            if (!panelFriendDelete) panelFriendDelete = GetComponentInChildren<PanelFriendDelete>(true);
            if (!panelFriendUnblock) panelFriendUnblock = GetComponentInChildren<PanelFriendUnblock>(true);
            if (!panelFriendQuote) panelFriendQuote = GetComponentInChildren<PanelFriendQuote>(true);
            if (!panelPlayerMenu) panelPlayerMenu = GetComponentInChildren<PanelPlayerMenu>(true);
            if (!panelFriendSearchSuggest) panelFriendSearchSuggest = GetComponentInChildren<PanelFriendSearchSuggest>(true);
            if (!panelGiftShard) panelGiftShard = GetComponentInChildren<PanelGiftShard>(true);
            if (!panelRequestShard) panelRequestShard = GetComponentInChildren<PanelRequestShard>(true);
            if (!panelGiftShardConfirm) panelGiftShardConfirm = GetComponentInChildren<PanelGiftShardConfirm>(true);
            if (!panelFriendSupport) panelFriendSupport = GetComponentInChildren<PanelFriendSupport>(true);
            if (!panelBestFriend) panelBestFriend = GetComponentInChildren<PanelBestFriend>(true);
            if (!panelBestFriendApproval) panelBestFriendApproval = GetComponentInChildren<PanelBestFriendApproval>(true);

            if (!panelEventCenter) panelEventCenter = GetComponentInChildren<PanelEventCenter>(true);
            if (!panelSevenDayFestival) panelSevenDayFestival = GetComponentInChildren<PanelSevenDayFestival>(true);
            if (!panelDragonSoul) panelDragonSoul = GetComponentInChildren<PanelDragonSoul>(true);
            if (!panelSaiyanLegend) panelSaiyanLegend = GetComponentInChildren<PanelSaiyanLegend>(true);
            if (!panelSaiyanReward) panelSaiyanReward = GetComponentInChildren<PanelSaiyanReward>(true);
            if (!panelSaiyanReceiveHero) panelSaiyanReceiveHero = GetComponentInChildren<PanelSaiyanReceiveHero>(true);
            if (!panelTimeRealm) panelTimeRealm = GetComponentInChildren<PanelTimeRealm>(true);
            if (!panelTimeRealmMission) panelTimeRealmMission = GetComponentInChildren<PanelTimeRealmMission>(true);
            if (!panelTimeRealmSelectHero) panelTimeRealmSelectHero = GetComponentInChildren<PanelTimeRealmSelectHero>(true);
            if (!panelTimeRealmAttribute) panelTimeRealmAttribute = GetComponentInChildren<PanelTimeRealmAttribute>(true);
            if (!panelTimeRealmReward) panelTimeRealmReward = GetComponentInChildren<PanelTimeRealmReward>(true);
            if (!panelLimitedTeammate) panelLimitedTeammate = GetComponentInChildren<PanelLimitedTeammate>(true);
            if (!panelLimitedTeammateRanking) panelLimitedTeammateRanking = GetComponentInChildren<PanelLimitedTeammateRanking>(true);
            if (!panelSuperSale) panelSuperSale = GetComponentInChildren<PanelSuperSale>(true);
            if (!panelLimitedActivity) panelLimitedActivity = GetComponentInChildren<PanelLimitedActivity>(true);
            if (!panelDoubleWheel) panelDoubleWheel = GetComponentInChildren<PanelDoubleWheel>(true);
            if (!panelGoldFortune) panelGoldFortune = GetComponentInChildren<PanelGoldFortune>(true);
            if (!panelRateApp) panelRateApp = GetComponentInChildren<PanelRateApp>(true);
            if (!panelReward) panelReward = GetComponentInChildren<PanelReward>(true);

            if (!panelPlayground) panelPlayground = GetComponentInChildren<PanelPlayground>(true);
            if (!panelPoker) panelPoker = GetComponentInChildren<PanelPoker>(true);
            if (!panelPokerResult) panelPokerResult = GetComponentInChildren<PanelPokerResult>(true);
            if (!panelPokerPayout) panelPokerPayout = GetComponentInChildren<PanelPokerPayout>(true);
            if (!panelDice) panelDice = GetComponentInChildren<PanelDice>(true);
            if (!panelDiceBet) panelDiceBet = GetComponentInChildren<PanelDiceBet>(true);
            if (!panelDiceResult) panelDiceResult = GetComponentInChildren<PanelDiceResult>(true);
            if (!panelPetRace) panelPetRace = GetComponentInChildren<PanelPetRace>(true);
            if (!panelPetRaceBet) panelPetRaceBet = GetComponentInChildren<PanelPetRaceBet>(true);
            if (!panelPetRaceOdds) panelPetRaceOdds = GetComponentInChildren<PanelPetRaceOdds>(true);
            if (!panelPetRaceRanking) panelPetRaceRanking = GetComponentInChildren<PanelPetRaceRanking>(true);
            if (!panelPetRaceResult) panelPetRaceResult = GetComponentInChildren<PanelPetRaceResult>(true);
            if (!panelScratchTheme) panelScratchTheme = GetComponentInChildren<PanelScratchTheme>(true);
            if (!panelScratch) panelScratch = GetComponentInChildren<PanelScratch>(true);
            if (!panelQuiz) panelQuiz = GetComponentInChildren<PanelQuiz>(true);
            if (!panelQuizRanking) panelQuizRanking = GetComponentInChildren<PanelQuizRanking>(true);

            if (!panelHatchery) panelHatchery = GetComponentInChildren<PanelHatchery>(true);
            if (!panelHatchIncense) panelHatchIncense = GetComponentInChildren<PanelHatchIncense>(true);
            if (!panelHatchItem) panelHatchItem = GetComponentInChildren<PanelHatchItem>(true);
            if (!panelHatchDecoration) panelHatchDecoration = GetComponentInChildren<PanelHatchDecoration>(true);
            if (!panelHatchPlaceDecoration) panelHatchPlaceDecoration = GetComponentInChildren<PanelHatchPlaceDecoration>(true);
            if (!panelHatchDescendant) panelHatchDescendant = GetComponentInChildren<PanelHatchDescendant>(true);
            if (!panelHatchSuccess) panelHatchSuccess = GetComponentInChildren<PanelHatchSuccess>(true);
            if (!panelHatchSellDecoration) panelHatchSellDecoration = GetComponentInChildren<PanelHatchSellDecoration>(true);

            GetComponentsInChildren(true, panelList);
        }
#endif

        public void StartClass()
        {
            foreach (var panel in panelList) panel.StartClass();
        }
    }
}
