CREATE TABLE chores (
    id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    description VARCHAR(255),
    is_complete BOOL DEFAULT false,
    type ENUM(
        'none',
        'bedroom',
        'bathroom',
        'kitchen',
        'garage',
        'living room',
        'outside'
    ) NOT NULL,
    assignedDate DATE NOT NULL
);

-- snake case is the best practice for the database side. is_complete ✅ assignedDate ❌ but we already created and I want to keep reference for later.

DROP TABLE chores;

INSERT INTO
    chores (
        name,
        description,
        is_complete,
        type,
        assignedDate
    )
VALUES (
        "Walk the racoons",
        "Don't go to the dog park, we are banned for life.",
        FALSE,
        'outside',
        '2026-02-08'
    ),
    (
        "Start a cult following",
        "Talking is just pushing air out of your body as your mouth moves",
        TRUE,
        'bathroom',
        '2026-04-01'
    ),
    (
        "Mow the lawn",
        "Front yard and side strip, remove leaves and clippings.",
        FALSE,
        'outside',
        '2026-03-15'
    ),
    (
        "Wash the dishes",
        "Include pots and pans, hand-wash delicate items.",
        FALSE,
        'kitchen',
        '2026-09-20'
    ),
    (
        "Vacuum living room",
        "Under couch cushions and rugs; move small furniture.",
        TRUE,
        'living room',
        '2026-01-28'
    ),
    (
        "Clean bathroom sink",
        "Remove toothpaste and soap scum; polish fixtures.",
        FALSE,
        'bathroom',
        '2026-07-13'
    ),
    (
        "Organize garage",
        "Sort tools, boxes, and sweep the floor.",
        FALSE,
        'garage',
        '2026-05-03'
    ),
    (
        "Make the bed",
        "Change sheets and fluff pillows; tidy bedside.",
        TRUE,
        'bedroom',
        '2026-01-11'
    );