using System;
using Microsoft.AspNetCore.Mvc;

namespace KangUMS.Web.Controllers;

public class UserController : Controller
{
   public IActionResult index()
    {
        return View();
    }

}
