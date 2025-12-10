using System.Web.Mvc;

namespace Harmonia.Models.Security
{

    public class FiltroSesion: ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var contexto = filterContext.HttpContext;
            if (contexto.Session["Id"] == null)
            {
                filterContext.Result = new RedirectResult("~/Home/Index");
                return;
            }
            base.OnActionExecuting(filterContext);
        }
    }

    public class FiltroProfesores : ActionFilterAttribute
    {

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var contexto = filterContext.HttpContext;

            var idRol = contexto.Session["IdRol"];

            if (idRol == null || idRol.ToString() != "3")
            {
                filterContext.Result = new RedirectResult("~/Home/Principal");
                return;
            }

            base.OnActionExecuting(filterContext);
        }

    }

    public class FiltroAdministrador : ActionFilterAttribute
    {

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var contexto = filterContext.HttpContext;

            var idRol = contexto.Session["IdRol"];

            if (idRol == null || idRol.ToString() != "1")
            {
                filterContext.Result = new RedirectResult("~/Home/Principal");
                return;
            }

            base.OnActionExecuting(filterContext);
        }

    }
    public class FiltroEstudiante : ActionFilterAttribute
    {

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var contexto = filterContext.HttpContext;

            var idRol = contexto.Session["IdRol"];

            if (idRol == null || idRol.ToString() != "2")
            {
                filterContext.Result = new RedirectResult("~/Home/Principal");
                return;
            }

            base.OnActionExecuting(filterContext);
        }

    }
}