using BlogSitesi.Models;
using BusinessLayer.Concrete;
using BusinessLayer.ValidationRules;
using DataAccessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using EntityLayer.Concrete;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BlogSitesi.Controllers
{

	[AllowAnonymous]

	public class WriterController : Controller
	{

		WriterManager wm=new WriterManager(new EfWriterRepository());
		private readonly UserManager<AppUser> _userManager;

        public WriterController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        [Authorize]

		public IActionResult Index()
		{
			var usermail = User.Identity.Name;
			ViewBag.v = usermail;
			Context c = new Context();
            var writername=c.Writers.Where(x=>x.WriterMail==usermail).Select(y=>y.WriterName).FirstOrDefault();
			ViewBag.v2=writername;
			return View();
		}
		public IActionResult WriterProfile()
		{
			return View();
		}
		
		public IActionResult WriterMail()
		{
			return View();
		}
		
		public IActionResult Test()
		{
			return View();
		}
      
        public PartialViewResult WriterNavbarPartial()
		{
			return PartialView();
		}
        
        public PartialViewResult WriterFooterPartial()
		{
			return PartialView();
		}

	
		[HttpGet]
		public async Task<IActionResult> WriterEditProfile()
		{

			//Context c = new Context();
			//         var username = User.Identity.Name;
			//var usermail=c.Users.Where(x=>x.UserName==username).Select(y=>y.Email).FirstOrDefault();
			//UserManager userManager = new UserManager(new EfUserRepository());
			//         var writerID = c.Writers.Where(x => x.WriterMail == usermail).Select(x => x.WriterID).FirstOrDefault();
			//         var writervalues = wm.TGetById(writerID);
			//return View(writervalues);

			//var username = await _userManager.FindByNameAsync(User.Identity.Name);
			//var id=c.Users.Where(x=>x.UserName==)
			//var id=c.Users.Where(x=>x.Email==usermail).Select(y=>y.Id).FirstOrDefault();
			//var values=userManager.TGetById(id);
			var values = await _userManager.FindByNameAsync(User.Identity.Name);
			UserUpdateViewModel model=new UserUpdateViewModel();
            model.mail = values.Email;
            model.namesurname = values.NameSurname;
            model.imageurl = values.ImageUrl;
			model.username = values.UserName;
            return View(model);
		}
     
        [HttpPost]

		public async Task<IActionResult> WriterEditProfile(UserUpdateViewModel model)
		{
			//WriterValidator wl=new WriterValidator();
			//ValidationResult results = wl.Validate(p);
			//UserManager userManager = new UserManager(new EfUserRepository());
			//userManager.TUpdate(p);
			var values = await _userManager.FindByNameAsync(User.Identity.Name);
            values.Email = model.mail;
            values.NameSurname = model.namesurname;
            values.ImageUrl = model.imageurl;
            values.UserName = model.username;
			values.PasswordHash = _userManager.PasswordHasher.HashPassword(values, model.password);
			var result=await _userManager.UpdateAsync(values);

            return RedirectToAction("Index","Dashboard");
			
		}

		
		[HttpGet]
		public IActionResult WriterAdd()
		{

		return View();
		}


      
		[HttpPost]
		public IActionResult WriterAdd(AddProfileImage p)
		{
			Writer w=new Writer();
			if (p.WriterImage != null)
			{
				var extension=Path.GetExtension(p.WriterImage.FileName);
				var newimagename=Guid.NewGuid()+extension;
				var location = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/WriterImageFiles/", newimagename);
				var stream=new FileStream(location,FileMode.Create);
				p.WriterImage.CopyTo(stream);
				w.WriterImage = newimagename;
			}
			w.WriterMail = p.WriterMail;
			w.WriterName=p.WriterName;
			w.WriterPassword=p.WriterPassword;
			w.WriterStatus=true;
			w.WriterAbout=p.WriterAbout;

			wm.TAdd(w);
		return RedirectToAction("Index","Dashboard"); 
		
		}
	

		

	}

	}

