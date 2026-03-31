using System;

namespace bookManagementSystem.members
{
    public class member
    {
        public int memberid { get; set; }
        public string name { get; set; } = string.Empty;
        public string phoneNumber { get; set; } = string.Empty;
        public string borrwobookdate { get; set; } = string.Empty;
        public string returnbookdate { get; set; } = string.Empty;
        public int bookid { get; set; }

        public member() { }

        public member(int memberid, string name, string phoneNumber, string borrwobookdate, string returnbookdate, int bookid)
        {
            this.memberid = memberid;
            this.name = name;
            this.phoneNumber = phoneNumber;
            this.borrwobookdate = borrwobookdate;
            this.returnbookdate = returnbookdate;
            this.bookid = bookid;
        }
    }
}
