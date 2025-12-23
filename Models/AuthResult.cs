namespace GlamoraAPI.Models
{
    public class AuthResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int? UserId { get; set; } // Optional
        public string Token { get; set; } // Optional for JWT

        public string UserName { get; set; }
        public object Data { get; set; }


        //add whatever data we want to display on the ui email and userName to display 
    }
}

