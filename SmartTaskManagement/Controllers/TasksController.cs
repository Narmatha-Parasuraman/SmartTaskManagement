using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartTaskManagement.Models;
using SmartTaskManagement.Services;
using System.Security.Claims;

namespace SmartTaskManagement.Controllers
{
    public class TasksController : Controller
    {
        private readonly CosmosTaskService _cosmosTaskService;

        private readonly BlobStorageService _blobStorageService;

        public TasksController(
     CosmosTaskService cosmosTaskService,
     BlobStorageService blobStorageService)
        {
            _cosmosTaskService = cosmosTaskService;
            _blobStorageService = blobStorageService;
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        // GET: /Tasks/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Tasks/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        // public async Task<IActionResult> Create(TaskItem task)
        public async Task<IActionResult> Create(
    TaskItem task,
    IFormFile? attachment)
        {
            if (!ModelState.IsValid)
            {
                return View(task);
            }

            // Temporary value for testing.
            // Later we'll replace this with the logged-in user's ID.
            //task.userId = "user-1";
            task.userId = GetUserId();
            if (attachment != null)
            {
                task.attachmentUrl =
                    await _blobStorageService.UploadFileAsync(attachment);
            }

            await _cosmosTaskService.CreateTaskAsync(task);

            return RedirectToAction(nameof(Success));
        }
        public async Task<IActionResult> Index(string searchText, string status)
        {
            // temporary user for now
            //string userId = "user-1";
            string userId = GetUserId();

            // var tasks = await _cosmosTaskService.GetTasksAsync(userId);
            var tasks = await _cosmosTaskService.GetTasksAsync(userId, searchText, status);
            foreach (var task in tasks)
            {
                if (!string.IsNullOrEmpty(task.attachmentUrl))
                {
                    task.AttachmentSasUrl = _blobStorageService.GetBlobSasUrl(task.attachmentUrl);
                }
            }
            ViewBag.SearchText = searchText;
            ViewBag.Status = status;
            return View(tasks);
        }
        public async Task<IActionResult> Edit(string id)
        {
            //string userId = "user-1";
            string userId = GetUserId();
            var task = await _cosmosTaskService.GetTaskByIdAsync(id, userId);

            if (task == null)
                return NotFound();

            return View(task);
        }

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(TaskItem task)
        //{
        //    if (!ModelState.IsValid)
        //        return View(task);

        //    await _cosmosTaskService.UpdateTaskAsync(task);

        //    return RedirectToAction(nameof(Index));
        //}

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(TaskItem task, IFormFile? attachment)
        {
            if (!ModelState.IsValid)
                return View(task);

            string userId = GetUserId();

            // Get existing task
            var existingTask = await _cosmosTaskService.GetTaskByIdAsync(task.id, userId);

            if (existingTask == null)
            {
                return NotFound();
            }

            // Preserve existing values
            task.userId = existingTask.userId;
            task.createdDate = existingTask.createdDate;
            task.isDeleted = existingTask.isDeleted;

            // Attachment Handling
            if (attachment != null && attachment.Length > 0)
            {
                // Delete old attachment
                if (!string.IsNullOrEmpty(existingTask.attachmentUrl))
                {
                    await _blobStorageService.DeleteFileAsync(existingTask.attachmentUrl);
                }

                // Upload new attachment
                task.attachmentUrl = await _blobStorageService.UploadFileAsync(attachment);
            }
            else
            {
                // Keep old attachment
                task.attachmentUrl = existingTask.attachmentUrl;
            }

            await _cosmosTaskService.UpdateTaskAsync(task);

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Delete(string id)
        {
            //string userId = "user-1";
            string userId = GetUserId();
            var task = await _cosmosTaskService.GetTaskByIdAsync(id, userId);

            if (task == null)
                return NotFound();

            return View(task);
        }

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> DeleteConfirmed(string id)
        //{
        //    //string userId = "user-1";
        //    string userId = GetUserId();
        //    var task = await _cosmosTaskService.GetTaskByIdAsync(id, userId);

        //    if (task != null)
        //    {
        //        await _cosmosTaskService.DeleteTaskAsync(task);
        //    }

        //    return RedirectToAction(nameof(Index));
        //}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            string userId = GetUserId();

            // Get the task first
            var task = await _cosmosTaskService.GetTaskByIdAsync(id, userId);

            if (task == null)
            {
                return NotFound();
            }

            // Delete attachment from Blob Storage
            if (!string.IsNullOrEmpty(task.attachmentUrl))
            {
                await _blobStorageService.DeleteFileAsync(task.attachmentUrl);
            }

            // Soft delete the task
            await _cosmosTaskService.DeleteTaskAsync(task);   // ✅ Correct
            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Dashboard()
        {
            //string userId = "user-1";
            string userId = GetUserId();
            var tasks = await _cosmosTaskService.GetTasksAsync(userId);

            var model = new
            {
                Total = tasks.Count,
                Pending = tasks.Count(x => x.status == "New" || x.status == "In Progress"),
                Completed = tasks.Count(x => x.status == "Completed"),
                Overdue = tasks.Count(x => x.dueDate < DateTime.UtcNow && x.status != "Completed"),
                RecentTasks = tasks.OrderByDescending(x => x.createdDate).Take(5).ToList()
            };

            return View(model);
        }

        [Authorize]
        public async Task<IActionResult> ViewAttachment(string id)
        {
            string userId = GetUserId();

            var task = await _cosmosTaskService.GetTaskByIdAsync(id, userId);

            if (task == null || string.IsNullOrEmpty(task.attachmentUrl))
            {
                return NotFound();
            }

            string sasUrl = _blobStorageService.GetBlobSasUrl(task.attachmentUrl);

            return Redirect(sasUrl);
        }
        public IActionResult Success()
        {
            return View();
        }
    }
}
