using Microsoft.AspNetCore.Mvc.Filters;

namespace VegefoodsApp.Auth
{
    // Gắn [AdminAuth] lên action/controller nào cần đăng nhập admin mới được gọi.
    // Kiểm tra header "X-Admin-Token" gửi lên có hợp lệ trong AdminTokenStore hay không.
    public class AdminAuthAttribute : Attribute, IAsyncAuthorizationFilter
    {
        public Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            var tokenStore = context.HttpContext.RequestServices.GetRequiredService<AdminTokenStore>();
            var token = context.HttpContext.Request.Headers["X-Admin-Token"].FirstOrDefault();

            if (!tokenStore.IsValid(token))
            {
                context.Result = new Microsoft.AspNetCore.Mvc.UnauthorizedObjectResult(
                    new { message = "Bạn cần đăng nhập quản trị để thực hiện thao tác này." });
            }

            return Task.CompletedTask;
        }
    }
}
