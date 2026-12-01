using Final.Web.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace Final.Web.Controllers
{
    public class PostController : Controller
    {

        private readonly IHttpRequestService _http;

        public PostController(IHttpRequestService http)
        {
            _http = http;
        }

        public async Task<IActionResult> Index()
        {
            _http.AddOrSetHeader("accept-lan", "ar");
            _http.AddOrSetHeader("dd", "ddd");

            _http.AddOrSetQueryParams("id", "1");
            _http.AddOrSetQueryParams("id", "1");

            _http.AddOrSetQueryParams("id", "1");

            var post = new CreatePostDto()
            {
                UserId = 4,
                FullName = "ff",
                Emil = "fff"
            };

            var result = await _http.SendRequest<List<PostViewModel>, object>("https://jsonplaceholder.typicode.com/posts", HttpMethod.Get, new JsonRequestBody(post));
            return View(result.SuccessResult);
        }

    }
}
