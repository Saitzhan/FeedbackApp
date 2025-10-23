using Microsoft.AspNetCore.Mvc;
using FeedbackApp.Models;

namespace FeedbackApp.Controllers
{
    public class FeedbackController:Controller
    {
        private readonly ApplicationContext _context;

        public FeedbackController(ApplicationContext context)
        {
            _context = context;
        }


        //GET: Feedback/Index
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        //POST: Feedback/Send

        [HttpPost]
        public IActionResult Index(Feedback feedback)
        {
            if (ModelState.IsValid)
            {
                _context.Feedbacks.Add(feedback);
                _context.SaveChanges();
                ViewBag.Message = "Спасибо мы получили ваше сообщение";
            }
            return View("Index");
        }

        public IActionResult List()
        {
            var messages=_context.Feedbacks.ToList();
            return View (messages);
        }

    }
}
