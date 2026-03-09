using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MovieReviews.Data;
using MovieReviews.Models;

[Authorize]
public class ReviewsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ReviewsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Create(int movieId)
    {
        ViewData["MovieId"] = movieId;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Review review)
    {
        if (ModelState.IsValid)
        {
            review.IsPublished = true;

            _context.Add(review);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Movies", new { id = review.MovieId });
        }

        return View(review);
    }
}