using GerenciarLivrosApi.Enums;

namespace GerenciarLivrosApi.Communication.Requests
{
    public class RequestLivrosJson
    {
        public int Id { get; set; }
        public string title { get; set; } = string.Empty;

        public string author { get; set; } = string.Empty;

        public List<Genre>? genre { get; set; }
        public float price { get; set; } 

        public int stock { get; set; }

    }
}
