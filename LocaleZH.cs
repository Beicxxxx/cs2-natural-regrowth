using System.Collections.Generic;
using Colossal;

namespace NaturalRegrowth
{
    // Simplified Chinese (zh-HANS) strings, translated from the en-US source.
    public sealed class LocaleZH : IDictionarySource
    {
        private readonly Setting m_Setting;

        public LocaleZH(Setting setting)
        {
            m_Setting = setting;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(
            IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Setting.GetSettingsLocaleID(), "自然再生" },
                { m_Setting.GetOptionTabLocaleID(Setting.kSection), "主要" },

                { m_Setting.GetOptionGroupLocaleID(Setting.kMainGroup), "繁殖" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ReproductionRate)), "繁殖速率" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ReproductionRate)), "成年树木在附近生成新树苗的速度。数值越高繁殖越快；设为 0% 时基本暂停繁殖。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.LocalDensityCap)), "局部密度上限" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.LocalDensityCap)), "小范围内允许的最大树木数量，达到后该处停止繁殖。数值越低森林越稀疏，越高则越茂密。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.SpawnRadius)), "生成半径" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.SpawnRadius)), "新树苗可出现在距母树多远（米）的位置。数值越大树木分布越分散，越小则越靠近母树。密度检测的采样范围为该半径的两倍。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.GrowthRate)), "生长速度倍率" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.GrowthRate)), "本 mod 生成的幼树（树苗和青年树）的成熟速度。1 为游戏原速。数值越高长得越快：设为 2 时每次生长量翻倍，最高 10（十倍速）。生长的时间间隔与游戏原版相同，只改变每次的生长量。" },
            };
        }

        public void Unload() { }
    }
}
