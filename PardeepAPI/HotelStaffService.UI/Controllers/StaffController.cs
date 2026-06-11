using System;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using HotelStaffService.Application.DTOs;
using HotelStaffService.Application.Features.Staff.Queries;

namespace HotelStaffService.UI.Controllers
{
    public class StaffController : Controller
    {
        private readonly HttpClient _http;
        public StaffController(IHttpClientFactory http) { _http = http.CreateClient(); }

        public async Task<IActionResult> Index()
        {
            var query = new GetStaffListQuery();
            var result = await _http.GetFromJsonAsync<PagedResult<StaffMemberDto>>("/api/staff");
            return View(result);
        }

        public async Task<IActionResult> Details(Guid id)
        {
            var item = await _http.GetFromJsonAsync<StaffMemberDto>($"/api/staff/{id}");
            if (item == null) return NotFound();
            return View(item);
        }

        public IActionResult Create() => View(new CreateUpdateStaffMemberDto());

        [HttpPost]
        public async Task<IActionResult> Create(CreateUpdateStaffMemberDto dto)
        {
            var res = await _http.PostAsJsonAsync("/api/staff", dto);
            if (!res.IsSuccessStatusCode) ModelState.AddModelError("", "Failed to create");
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var item = await _http.GetFromJsonAsync<StaffMemberDto>($"/api/staff/{id}");
            if (item == null) return NotFound();
            var edit = new CreateUpdateStaffMemberDto
            {
                EmployeeCode = item.EmployeeCode,
                FirstName = item.FirstName,
                LastName = item.LastName,
                Email = item.Email,
                PhoneNumber = item.PhoneNumber,
                Department = item.Department,
                Designation = item.Designation,
                Salary = item.Salary,
                JoiningDate = item.JoiningDate,
                IsActive = item.IsActive
            };
            return View(edit);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Guid id, CreateUpdateStaffMemberDto dto)
        {
            var res = await _http.PutAsJsonAsync($"/api/staff/{id}", dto);
            if (!res.IsSuccessStatusCode) ModelState.AddModelError("", "Failed to update");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var res = await _http.DeleteAsync($"/api/staff/{id}");
            return RedirectToAction(nameof(Index));
        }
    }
}
