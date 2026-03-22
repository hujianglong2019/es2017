//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;

//namespace GameNet
//{
//    public class Game
//    {
//        private int seed;
//        private System.Random random;

//        private DateTime _startDate;
//        private DateTime _currentData;

//        [NonSerialized]
//        public static Action CurrentDateChangeDelegte;
//        public DateTime CurrentDate
//        {
//            get { return _currentData; }

//            protected set
//            {
//                _currentData = value;
//                if (CurrentDateChangeDelegte != null)
//                    CurrentDateChangeDelegte();
//            }
//        }

//        private Dictionary<int, Team> teams = new Dictionary<int, Team>();
//        private Dictionary<int, Member> members = new Dictionary<int, Member>();
//        private Dictionary<int, Cup> cups = new Dictionary<int, Cup>();

//        public void Init(int seedValue)
//        {
//            this.seed = seedValue;
//            random = new Random();
//        }

//        public void Continue()
//        {
//            CurrentDate = CurrentDate.AddDays(1);

//            foreach (var cp in this.cups)
//            {
//                cp.Value.Continue(CurrentDate);

//                //Sim Communication... Only the club in players competition will continue.
//                if (cp.Value.GetCurrentSeason().IsPlayerCompetition())
//                {
//                    foreach (var team in cp.Value.GetCurrentSeason()._teams)
//                    {
//                        if (!IsPlayerTeam(team))
//                        {
//                            EMClub club = GetTeam(team).GetClub();
//                            club.Continue();
//                        }
//                    }
//                }
//            }

//        }
//    }
//}
