namespace IntraBank.DTOs.CRUD.ProfilePic
{
    public class ProfilePicDTOs_Read
    {
        public Guid ProfilePicID { get; set; }

        public Guid UserAccountItBelongsToID { get; set; }

        public string ImageURL { get; set; } = String.Empty;
    }
}
