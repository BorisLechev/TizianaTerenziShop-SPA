using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TizianaTerenzi.Web.BindingModels
{
    public class SendGridBindingModel
    {
        [Required(ErrorMessage = "Full Name is required.")]
        public string SenderName { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Message is required.")]
        public string Message { get; set; }
    }
}
