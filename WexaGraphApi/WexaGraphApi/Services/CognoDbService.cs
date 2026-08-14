using Neo4j.Driver;
using WexaGraphApi.Exceptions;
namespace WexaGraphApi.Services;

using Neo4j.Driver.Mapping;
using WexaGraphApi.Models;

public class CognoDbService
{
    private readonly IDriver _driver;

    public CognoDbService(IConfiguration configuration)
    {
        var uri = configuration["CognoDb:Uri"];
        var username = configuration["CognoDb:Username"];
        var password = configuration["CognoDb:Password"];

        _driver = GraphDatabase.Driver(
            uri,
            AuthTokens.Basic(username, password)
        );
    }

    public async Task<string> TestConnectionAsync()
    {
        await using var session = _driver.AsyncSession();

        var result = await session.RunAsync(
            "RETURN 'Connected to CognoDB' AS message"
        );

        var record = await result.SingleAsync();

        return record["message"].As<string>();
    }

    public async Task<List<Candidate>> GetCandidatesForIssueAsync(string issueId)
    {
        try
        {
            var candidates = new List<Candidate>();

            await using var session = _driver.AsyncSession();

            var result = await session.RunAsync(
                """
            MATCH (i:Issue {id: $issueId})
            OPTIONAL MATCH (i)-[:REQUIRES_SKILL]->(s:Skill)
                                 <-[r:HAS_SKILL]-
                                 (candidate:User)
            WHERE candidate.status = "Available"
            RETURN
                i.id AS issueId,
                i.title AS issueTitle,
                candidate.id AS userId,
                candidate.name AS name,
                candidate.email AS email,
                s.name AS skill,
                r.experienceYears AS experience
            ORDER BY r.experienceYears DESC
            """,
                new { issueId }
            );

            var records = await result.ToListAsync();

            if (records.Count == 0)
            {
                throw new KeyNotFoundException(
                    $"Issue '{issueId}' was not found.");
            }

            foreach (var record in records)
            {
                if (!record.TryGet<string>("userId", out var userId) || userId == null)
                    continue;

                candidates.Add(new Candidate
                {
                    UserId = userId,
                    Name = record.Get<string>("name"),
                    Email = record.Get<string>("email"),
                    Skill = record.Get<string>("skill"),
                    Experience = record.Get<int>("experience")
                });
            }

            return candidates;
        }
        catch (Neo4jException ex)
        {
            throw new DatabaseUnavailableException(
                "Unable to communicate with the graph database.",
                ex);
        }
    }

    public async Task<Issue> GetIssueAsync(string issueId)
    {
        try
        {
            await using var session = _driver.AsyncSession();

            var result = await session.RunAsync(
                """
            MATCH (i:Issue {id: $issueId})
            RETURN
                i.id AS id,
                i.title AS title,
                i.description AS description,
                i.priority AS priority,
                i.status AS status
            """,
                new { issueId }
            );

            var record = await result.SingleOrDefaultAsync();

            if (record == null)
            {
                throw new KeyNotFoundException(
                    $"Issue '{issueId}' was not found.");
            }

            return new Issue
            {
                Id = record["id"].As<string>(),
                Title = record["title"].As<string>(),
                Description = record["description"].As<string>(),
                Priority = record["priority"].As<string>(),
                Status = record["status"].As<string>()
            };
        }
        catch (Neo4jException ex)
        {
            throw new DatabaseUnavailableException(
                "Unable to communicate with the graph database.",
                ex);
        }
    }




    public async Task<Issue> CreateIssueAsync(CreateIssueRequest request)
    {
        try
        {
            await using var session = _driver.AsyncSession();

            var result = await session.RunAsync(
                """
            MATCH (s:Skill {id: $skillId})

            CREATE (i:Issue {
                id: $id,
                title: $title,
                description: $description,
                priority: $priority,
                status: "Open"
            })

            CREATE (i)-[:REQUIRES_SKILL]->(s)

            RETURN
                i.id AS id,
                i.title AS title,
                i.description AS description,
                i.priority AS priority,
                i.status AS status
            """,
                new
                {
                    id = request.Id,
                    title = request.Title,
                    description = request.Description,
                    priority = request.Priority,
                    skillId = request.SkillId
                }
            );

            var record = await result.SingleAsync();

            return new Issue
            {
                Id = record["id"].As<string>(),
                Title = record["title"].As<string>(),
                Description = record["description"].As<string>(),
                Priority = record["priority"].As<string>(),
                Status = record["status"].As<string>()
            };
        }
        catch (Neo4jException ex)
        {
            throw new DatabaseUnavailableException(
                "Unable to communicate with the graph database.",
                ex);
        }
    }
 


    //  User Service

    public async Task<List<User>> GetUsersAsync()
    {
        try
        {
            var users = new List<User>();

            await using var session = _driver.AsyncSession();

            var result = await session.RunAsync(
                """
            MATCH (u:User)
            RETURN
                u.id AS id,
                u.name AS name,
                u.email AS email,
                u.status AS status
            ORDER BY u.name
            """
            );

            await result.ForEachAsync(record =>
            {
                users.Add(new User
                {
                    Id = record["id"].As<string>(),
                    Name = record["name"].As<string>(),
                    Email = record["email"].As<string>(),
                    Status = record["status"].As<string>()
                });
            });

            return users;
        }
        catch (Neo4jException ex)
        {
            throw new DatabaseUnavailableException(
                "Unable to communicate with the graph database.",
                ex);
        }
    }

    public async Task<User> GetUserAsync(string userId)
    {
        try
        {
            await using var session = _driver.AsyncSession();

            var result = await session.RunAsync(
                """
            MATCH (u:User {id: $userId})
            RETURN
                u.id AS id,
                u.name AS name,
                u.email AS email,
                u.status AS status
            """,
                new { userId }
            );

            var record = await result.SingleOrDefaultAsync();

            if (record == null)
            {
                throw new KeyNotFoundException(
                    $"User '{userId}' was not found.");
            }

            return new User
            {
                Id = record["id"].As<string>(),
                Name = record["name"].As<string>(),
                Email = record["email"].As<string>(),
                Status = record["status"].As<string>()
            };
        }
        catch (Neo4jException ex)
        {
            throw new DatabaseUnavailableException(
                "Unable to communicate with the graph database.",
                ex);
        }
    }

    public async Task<User> CreateUserAsync(CreateUserRequest request)
    {
        try
        {
            await using var session = _driver.AsyncSession();

            var result = await session.RunAsync(
                """
            CREATE (u:User {
                id: $id,
                name: $name,
                email: $email,
                status: $status
            })

            RETURN
                u.id AS id,
                u.name AS name,
                u.email AS email,
                u.status AS status
            """,
                new
                {
                    id = request.Id,
                    name = request.Name,
                    email = request.Email,
                    status = request.Status
                }
            );

            var record = await result.SingleAsync();

            return new User
            {
                Id = record["id"].As<string>(),
                Name = record["name"].As<string>(),
                Email = record["email"].As<string>(),
                Status = record["status"].As<string>()
            };
        }
        catch (Neo4jException ex)
        {
            throw new DatabaseUnavailableException(
                "Unable to communicate with the graph database.",
                ex);
        }
    }

    public async Task<User> UpdateUserAsync(
    string userId,
    UpdateUserRequest request)
    {
        try
        {
            await using var session = _driver.AsyncSession();

            var result = await session.RunAsync(
                """
            MATCH (u:User {id: $userId})

            SET
                u.name = $name,
                u.email = $email,
                u.status = $status

            RETURN
                u.id AS id,
                u.name AS name,
                u.email AS email,
                u.status AS status
            """,
                new
                {
                    userId = userId,
                    name = request.Name,
                    email = request.Email,
                    status = request.Status
                }
            );

            var record = await result.SingleOrDefaultAsync();

            if (record == null)
            {
                throw new KeyNotFoundException(
                    $"User '{userId}' was not found.");
            }

            return new User
            {
                Id = record["id"].As<string>(),
                Name = record["name"].As<string>(),
                Email = record["email"].As<string>(),
                Status = record["status"].As<string>()
            };
        }
        catch (Neo4jException ex)
        {
            throw new DatabaseUnavailableException(
                "Unable to communicate with the graph database.",
                ex);
        }
    }
    public async Task<List<UserSkill>> GetUserSkillsAsync(string userId)
    {
        try
        {
            var skills = new List<UserSkill>();

            await using var session = _driver.AsyncSession();

            var result = await session.RunAsync(
                """
            MATCH (u:User {id: $userId})
            OPTIONAL MATCH (u)-[r:HAS_SKILL]->(s:Skill)
            RETURN
                u.id AS userId,
                s.id AS skillId,
                s.name AS skillName,
                s.category AS category,
                r.experienceYears AS experienceYears
            """,
                new { userId }
            );

            await result.ForEachAsync(record =>
            {
                skills.Add(new UserSkill
                {
                    SkillId = record["skillId"].As<string>(),
                    SkillName = record["skillName"].As<string>(),
                    Category = record["category"].As<string>(),
                    ExperienceYears =
                        record["experienceYears"].As<int>()
                });
            });

            return skills;
        }
        catch (Neo4jException ex)
        {
            throw new DatabaseUnavailableException(
                "Unable to communicate with the graph database.",
                ex);
        }
    }

    public async Task<UserSkill> AddUserSkillAsync(
    string userId,
    AddUserSkillRequest request)
    {
        try
        {
            await using var session = _driver.AsyncSession();

            var result = await session.RunAsync(
                """
            MATCH (u:User {id: $userId})
            MATCH (s:Skill {id: $skillId})

            MERGE (u)-[r:HAS_SKILL]->(s)

            SET r.experienceYears = $experienceYears

            RETURN
                s.id AS skillId,
                s.name AS skillName,
                s.category AS category,
                r.experienceYears AS experienceYears
            """,
                new
                {
                    userId,
                    skillId = request.SkillId,
                    experienceYears = request.ExperienceYears
                }
            );

            var record = await result.SingleOrDefaultAsync();

            if (record == null)
            {
                throw new KeyNotFoundException(
                    $"User '{userId}' or skill '{request.SkillId}' was not found.");
            }

            return new UserSkill
            {
                SkillId = record["skillId"].As<string>(),
                SkillName = record["skillName"].As<string>(),
                Category = record["category"].As<string>(),
                ExperienceYears = record["experienceYears"].As<int>()
            };
        }
        catch (Neo4jException ex)
        {
            throw new DatabaseUnavailableException(
                "Unable to communicate with the graph database.",
                ex);
        }
    }

    public async Task<UserSkill> UpdateUserSkillAsync(
    string userId,
    string skillId,
    UpdateUserSkillRequest request)
    {
        try
        {
            await using var session = _driver.AsyncSession();

            var result = await session.RunAsync(
                """
            MATCH (u:User {id: $userId})
                  -[r:HAS_SKILL]->
                  (s:Skill {id: $skillId})

            SET r.experienceYears = $experienceYears

            RETURN
                s.id AS skillId,
                s.name AS skillName,
                s.category AS category,
                r.experienceYears AS experienceYears
            """,
                new
                {
                    userId,
                    skillId,
                    experienceYears= request.ExperienceYears
                }
            );

            var record = await result.SingleOrDefaultAsync();

            if (record == null)
            {
                throw new KeyNotFoundException(
                    $"Skill '{skillId}' is not assigned to user '{userId}'.");
            }

            return new UserSkill
            {
                SkillId = record["skillId"].As<string>(),
                SkillName = record["skillName"].As<string>(),
                Category = record["category"].As<string>(),
                ExperienceYears =
                    record["experienceYears"].As<int>()
            };
        }
        catch (Neo4jException ex)
        {
            throw new DatabaseUnavailableException(
                "Unable to communicate with the graph database.",
                ex);
        }
    }

    public async Task RemoveUserSkillAsync(
    string userId,
    string skillId)
    {
        try
        {
            await using var session = _driver.AsyncSession();

            var result = await session.RunAsync(
                """
            MATCH (u:User {id: $userId})
                  -[r:HAS_SKILL]->
                  (s:Skill {id: $skillId})

            DELETE r

            RETURN count(r) AS deleted
            """,
                new
                {
                    userId,
                    skillId
                }
            );

            var record = await result.SingleAsync();

            if (record["deleted"].As<int>() == 0)
            {
                throw new KeyNotFoundException(
                    $"Skill '{skillId}' is not assigned to user '{userId}'.");
            }
        }
        catch (Neo4jException ex)
        {
            throw new DatabaseUnavailableException(
                "Unable to communicate with the graph database.",
                ex);
        }
    }





    // Team Management



    public async Task<List<TeamMember>> GetManagedTeamAsync(
        string managerId)
    {
        try
        {
            await using var session = _driver.AsyncSession();

            var result = await session.RunAsync(
                """
            MATCH (manager:User {id: $managerId})

            OPTIONAL MATCH (manager)-[:MANAGES]->(employee:User)

            OPTIONAL MATCH (employee)-[:HAS_ROLE]->(role:Role)

            OPTIONAL MATCH (employee)
                  -[skillRel:HAS_SKILL]->
                  (skill:Skill)

            RETURN
                manager.id AS managerId,
                employee.id AS userId,
                employee.name AS name,
                employee.email AS email,
                employee.status AS status,
                role.name AS role,
                collect({
                    skillId: skill.id,
                    skillName: skill.name,
                    category: skill.category,
                    experienceYears: skillRel.experienceYears
                }) AS skills
            """,
                new { managerId }
            );

            var records = await result.ToListAsync();

            if (records.Count == 0)
            {
                throw new KeyNotFoundException(
                    $"Manager '{managerId}' was not found.");
            }

            var team = new List<TeamMember>();

            foreach (var record in records)
            {
                if (record["userId"] == null)
                    continue;

                var member = new TeamMember
                {
                    UserId = record["userId"].As<string>(),
                    Name = record["name"].As<string>(),
                    Email = record["email"].As<string>(),
                    Status = record["status"].As<string>(),
                    Role = record["role"] == null
                        ? ""
                        : record["role"].As<string>()
                };

                var skills =
                    record["skills"]
                        .As<List<Dictionary<string, object>>>();

                foreach (var skill in skills)
                {
                    if (skill["skillId"] == null)
                        continue;

                    member.Skills.Add(new UserSkill
                    {
                        SkillId =
                            skill["skillId"]?.ToString() ?? "",

                        SkillName =
                            skill["skillName"]?.ToString() ?? "",

                        Category =
                            skill["category"]?.ToString() ?? "",

                        ExperienceYears =
                            skill["experienceYears"] == null
                                ? 0
                                : Convert.ToInt32(
                                    skill["experienceYears"])
                    });
                }

                team.Add(member);
            }

            return team;
        }
        catch (Neo4jException ex)
        {
            throw new DatabaseUnavailableException(
                "Unable to communicate with the graph database.",
                ex);
        }
    }
    public async Task<IssueAssignment> AssignIssueAsync(
     string issueId,
     AssignIssueRequest request)
    {
        try
        {
            await using var session = _driver.AsyncSession();

            var result = await session.RunAsync(
                """
            MATCH (i:Issue {id: $issueId})
            MATCH (u:User {id: $userId})

            MATCH (i)-[:REQUIRES_SKILL]->(requiredSkill:Skill)

            MATCH (u)-[userSkill:HAS_SKILL]->(requiredSkill)

            MERGE (i)-[:ASSIGNED_TO]->(u)

            RETURN
                i.id AS issueId,
                i.title AS issueTitle,
                u.id AS userId,
                u.name AS userName,
                requiredSkill.name AS skillName,
                userSkill.experienceYears AS experienceYears
            """,
                new
                {
                    issueId = issueId,
                    userId = request.UserId
                }
            );

            var record = await result.SingleOrDefaultAsync();

            if (record == null)
            {
                throw new KeyNotFoundException(
                    "No matching issue assignment found.");
            }

            return new IssueAssignment
            {
                IssueId = record["issueId"].As<string>(),
                IssueTitle = record["issueTitle"].As<string>(),
                UserId = record["userId"].As<string>(),
                UserName = record["userName"].As<string>(),
                SkillName = record["skillName"].As<string>(),
                ExperienceYears =
                    record["experienceYears"].As<int>()
            };
        }
        catch (Neo4jException ex)
        {
            throw new DatabaseUnavailableException(
                "Unable to communicate with the graph database.",
                ex);
        }
    }

    public async Task<object> UpdateIssueStatusAsync(
      string issueId,
      UpdateIssueStatusRequest request)
    {
        try
        {
            await using var session = _driver.AsyncSession();

            // 1. Get the current issue status
            var currentResult = await session.RunAsync(
                """
            MATCH (i:Issue {id: $issueId})
            RETURN i.status AS status
            """,
                new
                {
                    issueId = issueId
                }
            );

            var currentRecord =
                await currentResult.SingleOrDefaultAsync();

            if (currentRecord == null)
            {
                throw new KeyNotFoundException(
                    $"Issue '{issueId}' was not found.");
            }

            var currentStatus =
                currentRecord["status"].As<string>();


            // 2. Validate the status transition
            if (!IsValidStatusTransition(
                    currentStatus,
                    request.Status))
            {
                throw new InvalidOperationException(
                    $"Invalid status transition: " +
                    $"{currentStatus} -> {request.Status}");
            }


            // 3. Check the user and update the issue
            var result = await session.RunAsync(
                """
            MATCH (i:Issue {id: $issueId})
            MATCH (u:User {id: $changedByUserId})

            SET i.status = $newStatus

            CREATE (i)-[:HAS_STATUS_HISTORY]->
                (h:StatusChange {
                    fromStatus: $previousStatus,
                    toStatus: $newStatus,
                    changedAt: datetime(),
                    changedByUserId: u.id,
                    changedByUserName: u.name
                })

            RETURN
                i.id AS issueId,
                i.status AS status,
                u.id AS changedByUserId,
                u.name AS changedByUserName
            """,
                new
                {
                    issueId = issueId,

                    changedByUserId =
                        request.ChangedByUserId,

                    previousStatus =
                        currentStatus,

                    newStatus =
                        request.Status
                }
            );


            // 4. Get the result
            var record =
                await result.SingleOrDefaultAsync();

            if (record == null)
            {
                throw new KeyNotFoundException(
                    $"User '{request.ChangedByUserId}' was not found.");
            }


            // 5. Return response
            return new
            {
                issueId =
                    record["issueId"].As<string>(),

                previousStatus =
                    currentStatus,

                currentStatus =
                    record["status"].As<string>(),

                changedByUserId =
                    record["changedByUserId"].As<string>(),

                changedByUserName =
                    record["changedByUserName"].As<string>()
            };
        }
        catch (Neo4jException ex)
        {
            throw new DatabaseUnavailableException(
                "Unable to communicate with the graph database.",
                ex);
        }
    }

    public async Task<IEnumerable<object>> GetIssueStatusHistoryAsync(
    string issueId)
    {
        try
        {
            await using var session = _driver.AsyncSession();

            var result = await session.RunAsync(
                """
        MATCH (i:Issue {id: $issueId})
              -[:HAS_STATUS_HISTORY]->
              (h:StatusChange)

        RETURN
            h.fromStatus AS fromStatus,
            h.toStatus AS toStatus,
            h.changedByUserId AS changedByUserId,
            h.changedByUserName AS changedByUserName,
            h.changedAt AS changedAt

        ORDER BY h.changedAt
        """,
                new
                {
                    issueId = issueId
                }
            );

            var records = await result.ToListAsync();

            return records.Select(record => new
            {
                fromStatus =
                    record["fromStatus"].As<string>(),

                toStatus =
                    record["toStatus"].As<string>(),

                changedByUserId =
                    record["changedByUserId"].As<string>(),

                changedByUserName =
                    record["changedByUserName"].As<string>(),

                // Use ToDateTimeOffset().UtcDateTime (or .LocalDateTime if preferred)
                changedAt =
                    record["changedAt"]
                        .As<ZonedDateTime>()
                        .ToDateTimeOffset()
                        .UtcDateTime
            });
        }
        catch (Neo4jException ex)
        {
            throw new DatabaseUnavailableException(
                "Unable to communicate with the graph database.",
                ex);
        }
    }
    public async Task<object> GetManagerDashboardAsync()
    {
        try
        {
            await using var session = _driver.AsyncSession();

            // 1. Issue count by status
            var statusResult = await session.RunAsync(
                """
            MATCH (i:Issue)
            RETURN
                i.status AS status,
                count(i) AS count
            ORDER BY status
            """
            );

            var issuesByStatus = (await statusResult.ToListAsync())
                .Select(record => new
                {
                    status = record["status"].As<string>(),
                    count = record["count"].As<long>()
                })
                .ToList();


            // 2. Issues assigned to each user
            var userWorkloadResult = await session.RunAsync(
                """
            MATCH (u:User)
            OPTIONAL MATCH (i:Issue)-[:ASSIGNED_TO]->(u)

            RETURN
                u.id AS userId,
                u.name AS userName,
                count(i) AS issueCount

            ORDER BY issueCount DESC
            """
            );

            var userWorkload = (await userWorkloadResult.ToListAsync())
                .Select(record => new
                {
                    userId = record["userId"].As<string>(),
                    userName = record["userName"].As<string>(),
                    issueCount = record["issueCount"].As<long>()
                })
                .ToList();


            // 3. Unassigned issues
            var unassignedResult = await session.RunAsync(
                """
            MATCH (i:Issue)
            WHERE NOT (i)-[:ASSIGNED_TO]->()
            RETURN
                i.id AS issueId,
                i.title AS title,
                i.status AS status,
                i.priority AS priority
            ORDER BY i.id
            """
            );

            var unassignedIssues = (await unassignedResult.ToListAsync())
                .Select(record => new
                {
                    issueId = record["issueId"].As<string>(),
                    title = record["title"].As<string>(),
                    status = record["status"].As<string>(),
                    priority = record["priority"].As<string>()
                })
                .ToList();


            // 4. Total issues
            var totalIssueResult = await session.RunAsync(
                """
            MATCH (i:Issue)
            RETURN count(i) AS total
            """
            );

            var totalIssueRecord =
                await totalIssueResult.SingleAsync();

            var totalIssues =
                totalIssueRecord["total"].As<long>();


            return new
            {
                totalIssues,
                issuesByStatus,
                userWorkload,
                unassignedIssues
            };
        }
        catch (Neo4jException ex)
        {
            throw new DatabaseUnavailableException(
                "Unable to communicate with the graph database.",
                ex);
        }
    }
 
    public async Task<List<Issue>> GetIssuesAsync()
    {
        try
        {
            await using var session =
                _driver.AsyncSession();

            var result = await session.RunAsync(
                """
            MATCH (i:Issue)

            RETURN
                i.id AS id,
                i.title AS title,
                i.description AS description,
                i.status AS status,
                i.priority AS priority

            ORDER BY i.id
            """
            );

            var issues = new List<Issue>();

            await result.ForEachAsync(record =>
            {
                issues.Add(
                    new Issue
                    {
                        Id = record["id"].As<string>(),

                        Title =
                            record["title"].As<string>(),

                        Description =
                            record["description"].As<string>(),

                        Status =
                            record["status"].As<string>(),

                        Priority =
                            record["priority"].As<string>()
                    }
                );
            });

            return issues;
        }
        catch (Neo4jException ex)
        {
            throw new DatabaseUnavailableException(
                "Unable to communicate with the graph database.",
                ex);
        }
    }

    public async Task<object?> GetIssueDetailsAsync(string issueId)
    {
        try
        {
            await using var session = _driver.AsyncSession();

            var result = await session.RunAsync(
                """
            MATCH (i:Issue {id: $issueId})

            OPTIONAL MATCH (i)-[:ASSIGNED_TO]->(u:User)
            OPTIONAL MATCH (i)-[:REQUIRES_SKILL]->(s:Skill)
            OPTIONAL MATCH (i)-[:HAS_STATUS_HISTORY]->(h:StatusChange)

            RETURN
                i.id AS issueId,
                i.title AS title,
                i.description AS description,
                i.status AS status,
                i.priority AS priority,

                u.id AS assignedUserId,
                u.name AS assignedUserName,

                collect(DISTINCT s.name) AS requiredSkills,

                collect(DISTINCT {
                    fromStatus: h.fromStatus,
                    toStatus: h.toStatus,
                    changedBy: h.changedByUserName,
                   changedAt: toString(h.changedAt)
                }) AS statusHistory
            """
                ,
                new { issueId }
            );

            var record = await result.SingleOrDefaultAsync();

            if (record == null)
                return null;

            return new
            {
                issueId = record["issueId"].As<string>(),
                title = record["title"].As<string>(),
                description = record["description"].As<string>(),
                status = record["status"].As<string>(),
                priority = record["priority"].As<string>(),

                assignedUserId = record["assignedUserId"].As<string?>(),
                assignedUserName = record["assignedUserName"].As<string?>(),

                requiredSkills = record["requiredSkills"].As<List<string>>(),

                statusHistory = record["statusHistory"]
                    .As<List<Dictionary<string, object>>>()
            };
        }
        catch (Exception ex)
        {
            //throw new DatabaseUnavailableException(
            //    "Unable to communicate with the graph database.",
            //    ex);

            Console.WriteLine(ex.ToString());
            throw;
        }
    }

    public async Task<IEnumerable<object>> FindSuitableUsersForIssueAsync(
    string issueId)
    {
        try
        {
            await using var session = _driver.AsyncSession();

            var result = await session.RunAsync(
                """
            MATCH (i:Issue {id: $issueId})
                  -[:REQUIRES_SKILL]->
                  (requiredSkill:Skill)

            MATCH (u:User)
                  -[userSkill:HAS_SKILL]->
                  (requiredSkill)

            RETURN
                u.id AS userId,
                u.name AS userName,
                collect({
                    skill: requiredSkill.name,
                    experienceYears: userSkill.experienceYears
                }) AS matchedSkills,
                count(requiredSkill) AS matchedSkillCount

            ORDER BY matchedSkillCount DESC
            """,
                new
                {
                    issueId = issueId
                }
            );

            var records = await result.ToListAsync();

            return records.Select(record => new
            {
                userId =
                    record["userId"].As<string>(),

                userName =
                    record["userName"].As<string>(),

                matchedSkills =
                    record["matchedSkills"].As<List<Dictionary<string, object>>>(),

                matchedSkillCount =
                    record["matchedSkillCount"].As<long>()
            });
        }
        catch (Neo4jException ex)
        {
            throw new DatabaseUnavailableException(
                "Unable to communicate with the graph database.",
                ex);
        }
    }

    public async Task<IEnumerable<object>> SearchIssuesAsync(
    string? status,
    string? priority,
    bool? assigned,
    string? search)
    {
        try
        {
            await using var session = _driver.AsyncSession();

            var result = await session.RunAsync(
                """
            MATCH (i:Issue)

            OPTIONAL MATCH (i)-[:ASSIGNED_TO]->(u:User)

            WHERE
                ($status IS NULL OR i.status = $status)
                AND
                ($priority IS NULL OR i.priority = $priority)
                AND
                ($assigned IS NULL OR
                    ($assigned = true AND u IS NOT NULL) OR
                    ($assigned = false AND u IS NULL))
                AND
                ($search IS NULL OR
                    toLower(i.title) CONTAINS toLower($search))

            RETURN
                i.id AS issueId,
                i.title AS title,
                i.description AS description,
                i.status AS status,
                i.priority AS priority,
                u.id AS assignedUserId,
                u.name AS assignedUserName

            ORDER BY i.id
            """,
                new
                {
                    status,
                    priority,
                    assigned,
                    search
                }
            );

            var records = await result.ToListAsync();

            return records.Select(record => new
            {
                issueId =
                    record["issueId"].As<string>(),

                title =
                    record["title"].As<string>(),

                description =
                    record["description"].As<string>(),

                status =
                    record["status"].As<string>(),

                priority =
                    record["priority"].As<string>(),

                assignedUserId =
                    record["assignedUserId"].As<string?>(),

                assignedUserName =
                    record["assignedUserName"].As<string?>()
            });
        }
        catch (Neo4jException ex)
        {
            throw new DatabaseUnavailableException(
                "Unable to communicate with the graph database.",
                ex);
        }
    }

    private bool IsValidStatusTransition(
        string currentStatus,
        string newStatus)
    {
        if (string.IsNullOrWhiteSpace(currentStatus) ||
            string.IsNullOrWhiteSpace(newStatus))
        {
            return false;
        }

        if (string.Equals(
            currentStatus,
            newStatus,
            StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return currentStatus switch
        {
            "Open" => newStatus == "Assigned",
            "Assigned" => newStatus == "InProgress",
            "InProgress" => newStatus == "Resolved",
            "Resolved" => newStatus == "Closed",
            "Closed" => false,
            _ => false
        };
    }
    public async Task<List<object>> GetSuitableUsersAsync(string issueId)
    {
        try
        {
            await using var session = _driver.AsyncSession();

            var result = await session.RunAsync(
                """
        MATCH (i:Issue {id: $issueId})
              -[:REQUIRES_SKILL]->(requiredSkill:Skill)

        MATCH (u:User)
              -[userSkill:HAS_SKILL]->(requiredSkill)

        RETURN DISTINCT
            u.id AS userId,
            u.name AS userName,
            requiredSkill.name AS skillName,
            userSkill.experienceYears AS experienceYears

        ORDER BY userSkill.experienceYears DESC
        """,
                new
                {
                    issueId
                }
            );

            var records = await result.ToListAsync(); // <-- changed from ListAsync to ToListAsync

            return records
                .Select(record => (object)new
                {
                    userId = record["userId"].As<string>(),
                    userName = record["userName"].As<string>(),
                    skillName = record["skillName"].As<string>(),
                    experienceYears =
                        record["experienceYears"].As<int>()
                })
                .ToList();
        }
        catch (Neo4jException ex)
        {
            throw new DatabaseUnavailableException(
                "Unable to communicate with the graph database.",
                ex);
        }
    }
}