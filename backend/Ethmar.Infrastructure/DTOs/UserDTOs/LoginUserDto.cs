using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace Ethmar.Infrastructure.DTOs.UserDTOs
{
    public class LoginUserDto
    {
        public int UserId { get; set; }
        public string TelegramUsername { get; set; }
        public string PasswordHash { get; set; }
    }
}
