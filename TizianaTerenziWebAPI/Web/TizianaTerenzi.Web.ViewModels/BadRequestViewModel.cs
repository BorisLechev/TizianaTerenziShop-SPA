namespace TizianaTerenzi.Web.ViewModels
{
    using Microsoft.AspNetCore.Mvc;
    using System;

    public class BadRequestViewModel : ProblemDetails
    {
        public Exception Message { get; set; }
    }
}
