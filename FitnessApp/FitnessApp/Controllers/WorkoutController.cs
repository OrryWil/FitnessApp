using FitnessApp.Data;
using FitnessApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Controllers
{
    public class WorkoutController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly FitnessAppContext _context;

        private readonly ILogger<WorkoutController> _logger;

        public WorkoutController(FitnessAppContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> workoutsList(int coachId)
        {
            if(coachId == -1)
            {
                return RedirectToAction("LogIn", "Account");
            }

            List<WorkoutInfo> dbworkoutInfo =  await GetWorkoutsInfoListByCoachID(coachId);
             ViewData["coachid"] = coachId;
           
            return View(dbworkoutInfo);
        }
        public async Task<IActionResult> ViewWorkout(int workoutInfoId)
        {
            
            WorkoutInfo dbworkoutInfo =  await GetWorkoutInfoByWorkoutInfoID(workoutInfoId);
            if (dbworkoutInfo.coachid == null)
            {
                return RedirectToAction("LogIn", "Account");
            }
            ViewData["coachid"] = dbworkoutInfo.coachid;
           
            return View("ViewWorkout",dbworkoutInfo);
        }

        public async Task<List<WorkoutInfo>> GetWorkoutsInfoListByCoachID(int CoachIDQuery)
        {
            return await _context.workoutinfo
                .Where(c => c.coachid == CoachIDQuery)
                .Select(c => new WorkoutInfo
                {
                    workoutinfoid = c.workoutinfoid,
                    coachid = c.coachid,
                    workoutname = c.workoutname,
                    workoutdate = c.workoutdate,
                    workoutassignments= _context.workoutassignments
                        .Where(a => a.workoutinfoid == c.workoutinfoid)
                        .Select(a => new WorkoutAssignments
                        {
                            assignmentid = a.assignmentid,
                            workoutinfoid = a.workoutinfoid,
                            athleteid = a.athleteid,
                            athlete = _context.athletes.FirstOrDefault(ath => ath.athleteid == a.athleteid),
                            workoutresults = _context.workoutresults
                                .Where(r => r.assignmentid == a.assignmentid)
                                .Select(r => new WorkoutResults
                                {
                                    completed = r.completed
                                }).ToList()
                        }).ToList()

                }).ToListAsync();
            
        }
        public async Task<WorkoutInfo> GetWorkoutInfoByWorkoutInfoID(int WorkoutInfoIDQuery)
        {
            return await _context.workoutinfo
                .Where(c => c.workoutinfoid == WorkoutInfoIDQuery)
                .Select(c => new WorkoutInfo
                {
                    workoutinfoid = c.workoutinfoid,
                    coachid = c.coachid,
                    workoutname = c.workoutname,
                    workoutdate = c.workoutdate,
                    workouts = _context.workouts
                        .Where(a=> a.workoutinfoid == c.workoutinfoid)
                        .Select(a => new Workouts
                        {
                            workoutid = a.workoutid,
                            workoutinfoid = a.workoutinfoid,
                            exerciseid = a.exerciseid,
                            exercise = _context.Exercises.FirstOrDefault(ex => ex.exerciseid == a.exerciseid),
                            workoutsets = a.workoutsets,
                            workoutreps = a.workoutreps,
                            workoutresults = _context.workoutresults
                                .Where(r => r.workoutid == a.workoutid)
                                .Select(r => new WorkoutResults
                                {
                                    assignmentid = r.assignmentid,
                                    askedweight = r.askedweight,
                                    actualweightdone = r.actualweightdone,
                                    completed = r.completed,
                                    workoutassignment = _context.workoutassignments.FirstOrDefault(wa => wa.assignmentid == r.assignmentid)
                                }).ToList()
                        }).ToList(),
                    workoutassignments= _context.workoutassignments
                        .Where(a => a.workoutinfoid == c.workoutinfoid)
                        .Select(a => new WorkoutAssignments
                        {
                            assignmentid = a.assignmentid,
                            workoutinfoid = a.workoutinfoid,
                            athleteid = a.athleteid,
                            athlete = _context.athletes.FirstOrDefault(ath => ath.athleteid == a.athleteid),
                            workoutresults = _context.workoutresults
                                .Where(r => r.assignmentid == a.assignmentid)
                                .Select(r => new WorkoutResults
                                {
                                    assignmentid = r.assignmentid,
                                    askedweight = r.askedweight,
                                    completed = r.completed
                                }).ToList()

                        }).ToList()
                }).FirstOrDefaultAsync();

        }

    }
}
