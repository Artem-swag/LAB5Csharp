using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_05_C__
{
    internal class Achievements
    {
        private int _clubId;
        private int _gold;
        private int _silver;
        private int _bronze;
        private int _cup;
        private int _failedCup;
        private int _championLeague;
        private int _failedChampionLeague;
        private int _europeLeague;
        private int _failedEuropeLeague;
        private int _cupOfCups;
        private int _failedCupOfCups;
        private int _conferenceLeague;
        private int _failedСonferenceLeague;
        public int ClubId
        {
            get { return _clubId; }
            set { _clubId = value; }
        }
        public int Gold
        {
            get { return _gold; }
            set { _gold = value; }
        }
        public int Silver
        {
            get { return _silver; }
            set { _silver = value; }
        }
        public int Bronze
        {
            get { return _bronze; }
            set { _bronze = value; }
        }
        public int Cup
        {
            get { return _cup; }
            set { _cup = value; }
        }
        public int FailedCup
        {
            get { return _failedCup; }
            set { _failedCup = value; }
        }
        public int ChampionLeague
        {
            get { return _championLeague; }
            set { _championLeague = value; }
        }
        public int FailedChampionLeague
        {
            get { return _failedChampionLeague; }
            set { _failedChampionLeague = value; }
        }
        public int EuropeLeague
        {
            get { return _europeLeague; }
            set { _europeLeague = value; }
        }
        public int FailedEuropeLeague
        {
            get { return _failedEuropeLeague; }
            set { _failedEuropeLeague = value; }
        }
        public int CupOfCups
        {
            get { return _cupOfCups; }
            set { _cupOfCups = value; }
        }
        public int FailedCupOfCups
        {
            get { return _failedCupOfCups; }
            set { _failedCupOfCups = value; }
        }
        public int ConferenceLeague
        {
            get { return _conferenceLeague; }
            set { _conferenceLeague = value; }
        }
        public int FailedConferenceLeague
        {
            get { return _failedСonferenceLeague; }
            set { _failedСonferenceLeague = value; }
        }
        public override string ToString()
        {
            return $"Клуб {ClubId}: "  +
                   $" | З={Gold} | С={Silver} | Б={Bronze} | " +
                   $"К={Cup} | ФК={FailedCup} | " +
                   $"ЛЧ={ChampionLeague} | ФЛЧ={FailedChampionLeague} | " +
                   $"ЛЕ={EuropeLeague} | ФЛЕ={FailedEuropeLeague} | " +
                   $"КОК={CupOfCups} | ФКОК={FailedCupOfCups} | " +
                   $"ЛК={ConferenceLeague} | ФЛК={FailedConferenceLeague}";
        }
    }
}
