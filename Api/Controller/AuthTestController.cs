using Microsoft.AspNetCore.Mvc;
using Api.Data;
using Microsoft.AspNetCore.Identity;
using Api.Model;
using Api.ModelDto;
using System.Net;
using Microsoft.EntityFrameworkCore;
using Api.Common;
using Api.Service;
using Microsoft.AspNetCore.Authorization;

namespace Api.Controller
{
    public class AuthTestController : StoreController
    {
        public AuthTestController(AppDbContext DbContext) 
        : base(DbContext)
        {
            
        }

        [HttpGet]
        public IActionResult Test1()
        {
            return Ok(new ResponseServer
            {
                StatusCode = HttpStatusCode.OK,
                Result = "Test1: Для всех"
            });
        }

        [HttpGet]
        [Authorize]
        public IActionResult Test2()
        {
            return Ok(new ResponseServer
            {
                StatusCode = HttpStatusCode.OK,
                Result = "Test2: Для авторизованных пользователей"
            });
        }

        [HttpGet]
        [Authorize(Roles = SharedData.Roles.Consumer)]
        public IActionResult Test3()
        {
            return Ok(new ResponseServer
            {
                StatusCode = HttpStatusCode.OK,
                Result = "Test3: Для авторизованных пользователей с правами Consumer"
            });
        }

        [HttpGet]
        [Authorize(Roles = SharedData.Roles.Admin)]
        public IActionResult Test4()
        {
            return Ok(new ResponseServer
            {
                StatusCode = HttpStatusCode.OK,
                Result = "Test4: Для авторизованных пользователей с правами Admin"
            });
        }

    }
}