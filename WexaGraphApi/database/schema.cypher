// ============================================
// WexaGraph Database Schema
// ============================================

// User ID must be unique
CREATE CONSTRAINT user_id_unique IF NOT EXISTS
FOR (u:User)
REQUIRE u.id IS UNIQUE;


// Skill ID must be unique
CREATE CONSTRAINT skill_id_unique IF NOT EXISTS
FOR (s:Skill)
REQUIRE s.id IS UNIQUE;


// Issue ID must be unique
CREATE CONSTRAINT issue_id_unique IF NOT EXISTS
FOR (i:Issue)
REQUIRE i.id IS UNIQUE;