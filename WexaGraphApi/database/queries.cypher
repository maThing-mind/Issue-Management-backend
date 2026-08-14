// ============================================
// Users
// ============================================

CREATE
(:User {
    id: "U001",
    name: "John Doe",
    email: "john.doe@example.com",
    status: "Available"
}),

(:User {
    id: "U002",
    name: "David Kumar",
    email: "david.kumar@example.com",
    status: "Available"
}),

(:User {
    id: "U003",
    name: "Sarah Wilson",
    email: "sarah.wilson@example.com",
    status: "Available"
}),

(:User {
    id: "U004",
    name: "Priya Sharma",
    email: "priya.sharma@example.com",
    status: "Available"
}),

(:User {
    id: "U005",
    name: "Michael Thomas",
    email: "michael.thomas@example.com",
    status: "Available"
});

// ============================================
// Skills
// ============================================

CREATE
(:Skill {
    id: "S001",
    name: ".NET"
}),

(:Skill {
    id: "S002",
    name: "Angular"
}),

(:Skill {
    id: "S003",
    name: "SQL"
}),

(:Skill {
    id: "S004",
    name: "Neo4j"
}),

(:Skill {
    id: "S005",
    name: "Azure"
});
// ============================================
// User Skills
// ============================================

MATCH (u:User {id: "U001"}),
      (s:Skill {id: "S002"})
CREATE (u)-[:HAS_SKILL {
    experienceYears: 3
}]->(s);


MATCH (u:User {id: "U002"}),
      (s:Skill {id: "S001"})
CREATE (u)-[:HAS_SKILL {
    experienceYears: 5
}]->(s);


MATCH (u:User {id: "U003"}),
      (s:Skill {id: "S002"})
CREATE (u)-[:HAS_SKILL {
    experienceYears: 4
}]->(s);


MATCH (u:User {id: "U003"}),
      (s:Skill {id: "S003"})
CREATE (u)-[:HAS_SKILL {
    experienceYears: 3
}]->(s);


MATCH (u:User {id: "U004"}),
      (s:Skill {id: "S004"})
CREATE (u)-[:HAS_SKILL {
    experienceYears: 4
}]->(s);


MATCH (u:User {id: "U005"}),
      (s:Skill {id: "S005"})
CREATE (u)-[:HAS_SKILL {
    experienceYears: 5
}]->(s);