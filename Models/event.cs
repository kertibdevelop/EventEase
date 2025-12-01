using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using System.ComponentModel.DataAnnotations;
//using Microsoft.AspNetCore.Components.Parameter;

namespace EventEase.Models
{
    public class Event
    {

        public enum EventSorting
        {
            ByNameAsc
            ,ByNameDesc
            ,ByDateAsc
            ,ByDateDesc
            ,ByLocationAsc
            ,ByLocationDesc
        }
        public static List<Event> events =new List<Event>();



        public static async Task addEvent(Event newEvent,Microsoft.JSInterop.IJSRuntime jsRuntime=null)
        {
            if (events == null)
            {
                await LoadFromLocalStorageAsync(jsRuntime);
            }
            events.Add(newEvent);
        }

        public static async Task<List<Event>> getEventsAsync(Microsoft.JSInterop.IJSRuntime jsRuntime=null,EventSorting sorting = EventSorting.ByDateAsc, bool onlyUpcoming = true)
        {

            await LoadFromLocalStorageAsync(jsRuntime);

            await jsRuntime.InvokeVoidAsync("console.log","events.Count:"+events.Count);
            List<Event> filteredEvents = events.ToList();
            await jsRuntime.InvokeVoidAsync("console.log","filteredEvents.Count:"+filteredEvents.Count);
            if (onlyUpcoming)
            {
                filteredEvents = filteredEvents.Where(e => e.isUpcoming).ToList();
            }
            await jsRuntime.InvokeVoidAsync("console.log","filteredEvents.Count:"+filteredEvents.Count);
            switch (sorting)
            {
                case EventSorting.ByNameAsc:
                    filteredEvents = filteredEvents.OrderBy(e => e.name).ToList();
                    break;
                case EventSorting.ByNameDesc:
                    filteredEvents = filteredEvents.OrderByDescending(e => e.name).ToList();
                    break;
                case EventSorting.ByDateAsc:
                    filteredEvents = filteredEvents.OrderBy(e => e.date).ToList();
                    break;
                case EventSorting.ByDateDesc:
                    filteredEvents = filteredEvents.OrderByDescending(e => e.date).ToList();
                    break;
                case EventSorting.ByLocationAsc:
                    filteredEvents = filteredEvents.OrderBy(e => e.location).ToList();
                    break;
                case EventSorting.ByLocationDesc:
                    filteredEvents = filteredEvents.OrderByDescending(e => e.location).ToList();
                    break;
                default:
                    filteredEvents = filteredEvents.OrderBy(e => e.date).ToList();
                    break;
            }
            await jsRuntime.InvokeVoidAsync("console.log","filteredEvents.Count:"+filteredEvents.Count);
            return filteredEvents;
        }

        public static async System.Threading.Tasks.Task SaveToLocalStorageAsync(Microsoft.JSInterop.IJSRuntime jsRuntime, string key = "events")
        {
            var json = System.Text.Json.JsonSerializer.Serialize(events);
            await jsRuntime.InvokeVoidAsync("localStorage.setItem", key, json);
        }

        public static async System.Threading.Tasks.Task LoadFromLocalStorageAsync(Microsoft.JSInterop.IJSRuntime jsRuntime, string key = "events")
        {
            if(jsRuntime == null){
                events = new List<Event>();
                return;
            }
            await jsRuntime.InvokeVoidAsync("console.log","Loading events from local storage");
            var json = await jsRuntime.InvokeAsync<string>("localStorage.getItem", key);
            if (string.IsNullOrWhiteSpace(json))
            {
                await jsRuntime.InvokeVoidAsync("console.log","IsNullOrWhiteSpace(json)");
                events = new List<Event>();
                return;
            }

            try
            {
                var loaded = System.Text.Json.JsonSerializer.Deserialize<List<Event>>(json);
                if (loaded != null)
                {
                    
                    events = loaded;
                    await jsRuntime.InvokeVoidAsync("console.log","events loaded...count:"+events.Count);
                }
            }
            catch(Exception e)
            {
                await jsRuntime.InvokeVoidAsync("console.log","Exception during deserialization:"+e.Message);
                events = new List<Event>();
            }
            await jsRuntime.InvokeVoidAsync("console.log","Event Loading finished");
        }

        public static ValidationResult? ValidateDate(DateTime? date, ValidationContext context)
        {
            if (!date.HasValue)
                return new ValidationResult("Date and time are required.");

            if (date.Value.Date < DateTime.Today)
                return new ValidationResult("Only future dates are allowed.");

            return ValidationResult.Success;
        }


        public readonly Guid id = Guid.NewGuid();

        [Parameter]
        [Required(ErrorMessage ="Name is required.")]
        [StringLength(100,MinimumLength = 3,ErrorMessage ="Name must be between 3 and 100 characters long.")]
        public string name { get; set; } = string.Empty;
        
        [Parameter]
        [StringLength(1000,MinimumLength = 0,ErrorMessage ="Description cannot exceed 1000 characters.")]
        public string description { get; set; } = string.Empty;
        
        [Parameter]
        [Required(ErrorMessage ="Location is required.")]
        [StringLength(200,MinimumLength = 3,ErrorMessage ="Location must be between 3 and 200 characters long.")]
        public string location { get; set; } = string.Empty;
        
        [Parameter]
        [Required(ErrorMessage ="Date and time are required.")]
        [CustomValidation(typeof(Event), nameof(ValidateDate))]
        public DateTimeOffset? date { get; set; } = null;
        
       

        public bool isUpcoming{
            get{
                if (date.HasValue==false) return false;
                return date > DateTime.Now;
            }

        }


        

    }
}
