namespace ApiProjectCamp.WebApi.Dtos.MessageDtos
{
    public class GetByIdMessageDtos
    {
        public int MessageId { get; set; }

        public string NameSurname { get; set; }

        public string Email { get; set; }

        public string Subject { get; set; }

        public string Content { get; set; }

        public DateTime CreatedDate { get; set; }

        public bool IsRead { get; set; }

    }
}
