using System;
using System.Collections.Generic;
using System.Text;

namespace StudentDashboard.Classes
{
    internal class CurrentUser
    {
        private static int currentUserID;
        public static int CurrentUserID
        {
            get
            {
                return currentUserID;
            }
            set
            {
                currentUserID = value;
            }
        }
    }
}

