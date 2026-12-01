using System;

namespace EntitiesLayer
{
    public class EUsers
    {
        public int Id { get; set; }        
        public string Name { get; set; }
        public string NationalID { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string TypeUser { get; set; }
        public bool State { get; set; }
        public DateTime CreationAt { get; set; }
        public DateTime ModificationAt { get; set; }
        public EUsers oUsersCreator { get; set; }
        public EUsers oUsersModification { get; set; }
    }
}