namespace ApiProjectCamp.WebApi.Dtos.MessageDtos
{
    public class CreateMessageDtos
    {
        public string NameSurname { get; set; }

        public string Email { get; set; }

        public string Subject { get; set; }

        public string Content { get; set; }

        public DateTime CreatedDate { get; set; }

        public bool IsRead { get; set; }

    }
}
