namespace TizianaTerenzi.Web.ViewModels
{
    public class SuccessViewModel<TModel>
    {
        public string Message { get; set; }

        public TModel Data { get; set; }
    }
}
