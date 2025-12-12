using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using webapi.DTOs;
using webapi.Interface.Repository;


namespace webapi.Filters;

public class AuthFilterAttribute: ActionFilterAttribute
{
    private int powerId;

    public AuthFilterAttribute(int powerId)
    {
        this.powerId = powerId;
    }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var service = context.HttpContext.RequestServices.GetService<IAuthorityRepository>();

        var urlHelper = context.HttpContext.RequestServices.GetService<IUrlHelper>();

        var identity = context.HttpContext.User.Identity;

        if (identity == null)
        {
            SetUnauthorizedResult(context);
        }
        else
        {

            var claims = context.HttpContext.User.Claims;

            var groupId = claims.Where(c => c.Type == "GroupId").Select(t => t.Value).First();

            if (groupId != null)
            {
                var authList = service.GetByCondition(item => item.GroupId.ToString() == groupId);

                bool flag = authList.Any(t => t.PageFunctionID == powerId);
                
                if (flag == false)
                {
                    SetUnauthorizedResult(context);
                }
            }
        }

        base.OnActionExecuting(context);
    }

    private void SetUnauthorizedResult(ActionExecutingContext context)
    {
        var statusCode = 401;
        var errorMessage = "未授權";
        var errorResponse = new ApiResponse<object>
        {
            StatusCode = statusCode,
            Data = "NoPermissions",
            Message = errorMessage
        };
        context.Result = new ObjectResult(errorResponse)
        {
            StatusCode = statusCode
        };
    }
}
