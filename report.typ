// ============================================================
// Software Requirements Specification (SRS) - Typst template
// Edit the variables below, then compile: typst compile srs.typ
// ============================================================

#let project = "Readiness"
#let version = "1.9"
#let author = "Miguel Ferreira, Miguel De Sousa, Bernardo Crista, Ana Silva"
#let date = datetime.today().display("[month repr:long] [day], [year]")
#let module = "C Sharp"
#let instructor = "Ricardo Canelas"

#set document(title: project + " - Software Requirements Specification", author: author)

#set page(
  paper: "a4",
  margin: (x: 2.5cm, y: 2.7cm),
  header: context {
    if counter(page).get().first() > 1 [
      #set text(size: 9pt, fill: gray)
      #project -- Software Requirements Specification #h(1fr) Version #version
      #v(-0.5em)
      #line(length: 100%, stroke: 0.5pt + gray)
    ]
  },
  footer: context {
    if counter(page).get().first() > 1 [
      #set text(size: 9pt, fill: gray)
      #line(length: 100%, stroke: 0.5pt + gray)
      #v(-0.5em)
      #h(1fr) Page #counter(page).display("1 of 1", both: true)
    ]
  },
)

#set text(font: "Libertinus Serif", size: 11pt)
#set par(justify: true, leading: 0.7em)
#set heading(numbering: "1.1.1")

#show heading.where(level: 1): it => {
  pagebreak(weak: true)
  v(0.5em)
  text(size: 18pt, weight: "bold", it)
  v(0.5em)
}
#show heading.where(level: 2): set text(size: 14pt)
#show heading.where(level: 3): set text(size: 12pt)
#show link: set text(fill: blue)
#show ref: set text(fill: blue)

// ---------- Helpers ----------

// A requirements table: pass rows as (id, description, priority)
#let req-table(..rows) = {
  let data = rows.pos()
  table(
    columns: (auto, 1fr),
    align: (left, left, center),
    stroke: 0.5pt + luma(180),
    fill: (_, y) => if y == 0 { luma(230) } else { none },
    inset: 7pt,
    [*ID*], [*Requirement*],
    ..data.flatten(),
  )
}

#let note(body) = block(
  fill: luma(245),
  stroke: (left: 3pt + gray),
  inset: 10pt,
  width: 100%,
  body,
)

// ---------- Title page ----------

#align(center + horizon)[
  #text(size: 28pt, weight: "bold")[Software Requirements \ Specification]
  #v(1em)
  #text(size: 18pt)[#project]
  #v(3em)
  #table(
    columns: (auto, auto),
    align: left,
    stroke: none,
    inset: 5pt,
    [*Version:*], [#version],
    [*Author:*], [#author],
    [*Date:*], [#date],
    [*Status:*], [Draft],
    [*Instructor:*], [#instructor]
  )
]

#pagebreak()

// ---------- Revision history ----------

#heading(outlined: false, numbering: none)[Revision History]

#table(
  columns: (auto, auto, auto, 1fr),
  stroke: 0.5pt + luma(180),
  fill: (_, y) => if y == 0 { luma(230) } else { none },
  inset: 7pt,
  [*Version*], [*Date*], [*Author*], [*Description of change*],
  [0.1], [2026-11-04], [all], [Initial draft],
  [1.0], [2026-11-02], [all], [Corrections],
  [1.5], [2026-12-04], [all], [Add API Table, remove junk, polish scope],
  [1.6], [2026-12-04], [all], [Polish Introduction and Finish Conclusion],
  [1.9], [2026-12-04], [all], [Add diagrams],
)

#v(2em)

// ---------- Table of contents ----------

#outline(title: [Table of Contents], depth: 3, indent: auto)

// ============================================================
// 1. Introduction
// ============================================================

= Introduction

== Purpose
The following document is presented as the final report for the work developed for #module DEV STREAM 2. Showing the ideas, work and processes used during the development of the project.

== Scope
The software product is called readiness (read + readiness) it is an identical software to Goodreads, and has its basic features to be considered a working MVP.
In this case, it allows users to sign in and sign up, it also allows them to add, remove books from their _read_ or _want to read_ list, it also allows users to add books to a whishlist
and more importantly it also allows users to review the books they have read, this in addition to the ability to add the time it took to read a certain book. 
This information can later be processed into different dashboards and data analysis workflows.

The software uses JWT authentication and Role-Based Access Control, which strictly separates Users from Administrators/Moderators. 
The latter possess the moderation power: to remove reviews if deemed inappropriate, to block or unblock users, to add or remove books.

Architecturally, the software uses MVC—separating data models, Controllers, Services, and Repositories. It has unit testing to prevent future breaking changes.
== Definitions, Acronyms, and Abbreviations
#table(
  columns: (auto, 1fr),
  stroke: 0.5pt + luma(180),
  fill: (_, y) => if y == 0 { luma(230) } else { none },
  inset: 7pt,
  [*Term*], [*Definition*],
  [SRS], [Software Requirements Specification],
  [API], [Application Programming Interface],
  [UI], [User Interface],
  [REST], [Representational State Transfer],
  [ERD], [Entity Relationship Diagram],
)

//== References
//- IEEE Std 830-1998 / ISO/IEC/IEEE 29148:2018, Requirements engineering
//- Other project documents (add here)

== Overview
This reports represents the techincal documentation of our Readiness API. It starts with an Introduction and Overall Description. 
It then details Specific Requirements (functional and non-functional). Afterwhich the domain model is presented with the ERD along with an example sequence diagram.
It concludes with a table of the API endpoints, future features and improvements along with our introspective criticism of what was or was not accomplished.


// ============================================================
// 2. Overall Description
// ============================================================

= Overall Description

== Product Perspective
Below is a system context diagram, @fig-context, that shows how each actor interacts with our API and internal database.

#figure(
    image("uml/systemDiagram/systemDiagram.svg", width: 80%),
  caption: [System context diagram],
) <fig-context>


== User Classes and Characteristics
#table(
  columns: (auto, 1fr),
  stroke: 0.5pt + luma(180),
  fill: (_, y) => if y == 0 { luma(230) } else { none },
  inset: 7pt,
  [*User class*], [*Characteristics*],
  [Moderator], [Manages reviews, new books, Author submition tickets and system configuration.],
  [Author], [Has access to the core features of the API, but also indicate which books belong to them.],
  [Standard User], [Uses core features of the API.],
  [Logged off User], [Uses mainly the listings and views the reviews]
)

// == Operating Environment
// Hardware, operating systems, browsers, and other software the product must work with.
== Assumptions and Dependencies
Since this is a prototype, some parts of the security are going to be ignored, for example JWT encryption is one of the parts, not only that
but also allowing .env variables to be injected through a .env and not with the c sharp standard.

As for the dependencies, we are currently relying on a few, like Xunit for Unit testing, AspNet Authentication package
this allows us to make sign in and sign on's more secure, the DotNetEnv package which allows us to read automatically
the .env variables, making the development more smooth and finally the OpenApi specification package, which
makes the API expose an endpoint showing a self-documenting user interface with all the paths the REST API provides.

// ============================================================
// 3. Specific Requirements
// ============================================================

= Specific Requirements

== Functional Requirements

=== User Authentication
#req-table(
  [RF-001], [O sistema deve permitir ao utilizador fazer sign up.],
  [RF-002], [O sistema deve permitir ao utilizador fazer sign in.],
  [RF-003], [O sistema deve permitir ao utilizador fazer logout.],
  [RF-004], [O sistema deve permitir ao utilizador recuperar a password.],
)

=== Data Management
#req-table(
  [RF-005], [O sistema deve permitir ao utilizador alterar as suas informações.],
  [RF-006], [O sistema deve permitir ao moderador bloquear um utilizador.],
  [RF-007], [O sistema deve permitir ao moderador adicionar um livro.],
  [RF-008], [O sistema deve permitir ao moderador remover uma review.],
  [RF-009], [O sistema deve permitir ao utilizador adicionar um livro há sua biblioteca.],
  [RF-010], [O sistema deve permitir ao utilizador remover um livro da sua biblioteca.],
  [RF-011], [O sistema deve permitir ao utilizador definir um livro como um desejo (wish).],
  [RF-012], [O sistema deve permitir ao utilizador remover um livro de ser um desejo (wish).],
  [RF-013], [O sistema deve permitir ao utilizador definir um livro como ‘lido’.],
  [RF-014], [O sistema deve permitir ao utilizador definir um livro como ‘para ler’.],
  [RF-015], [O sistema deve permitir ao utilizador adicionar uma review a um livro.],
  [RF-016], [O sistema deve obrigar ao utilizador dar um rating após efetuar uma review.],
  [RF-017], [O sistema deve permitir ao utilizador editar a sua review.],
  [RF-018], [O sistema deve permitir ao utilizador alterar o rating da sua review.],
  [RF-019], [O sistema deve permitir ao utilizador remover uma review sua.],
  [RF-020], [O sistema tem de mostrar quando uma review foi editada.],
  [RF-021], [O sistema tem de mostrar quando uma review foi apagada.],
  [RF-022], [O sistema deve permitir que a review seja vazia, mas tem de ter rating.],
  [RF-023], [O sistema deve permitir a utilizadores submeterem um ticket para serem autores.],
  [RF-024], [O sistema deve permitir ao moderador aceitar ou negar um ticket para um utilizador ser autor.],
  [RF-025], [O sistema deve permitir ao utilizador indicar, no ticket, os livros de que é autor.],
  [RF-026], [O sistema deve permitir ao moderador aceitar ou negar livros na lista do ticket (Ref: Req25).],
  [RF-027], [O sistema deve permitir ao utilizador definir uma meta de leitura.],
  [RF-028], [O sistema deve permitir ao utilizador ver se está ou não a cumprir com a meta de leitura definida.],
  [RF-029], [O sistema deve de enviar um e-mail a congratular o utilizador por ter atingido a sua meta de leitura.],
)

== External Interface Requirements

// === User Interfaces
// Describe screen layouts, navigation, accessibility, and UI standards.

// === Hardware Interfaces
// Describe supported devices and hardware interactions, if any.

=== Software Interfaces
The table below describes our API, the database used along with third-party services, and protocols.
#table(
  columns: (auto, 1fr, auto),
  stroke: 0.5pt + luma(180),
  fill: (_, y) => if y == 0 { luma(230) } else { none },
  inset: 7pt,
  [*Interface*], [*Description*], [*Protocol*],
  [MySql 8.4], [Persistent storage for users, books, and reviews. The API reads and writes records on every CRUD request.], [SQL over TCP],
  [REST API (provided)], [Exposes endpoints for managing books, reviews, user data and for authentication. Consumed by any HTTP client, such as a web or mobile front end.], [HTTP, REST,JSON],
  [JWT], [Used to authenticate requests. The API issues a signed token on login and validates it on protected endpoints.], [HTTP `Authorization: Bearer` header],
)

=== Communication Interfaces
#table(
  columns: (auto, 1fr, auto),
  stroke: 0.5pt + luma(180),
  fill: (_, y) => if y == 0 { luma(230) } else { none },
  inset: 7pt,
  [*Aspect*], [*Description*], [*Standard*],
  [Transport], [All client communication happens over HTTP], [HTTP],
  [Message format], [Request and response bodis are JSON with the header `Content-Type: application/json`.], [JSON],
  [Authentication], [Clients send the JWT in the `Authorization` header on every protected endpoint.], [Bearer token (JWT)],
  [Error handling], [Standard HTTP status codes are used.], [HTTP status codes],
)

== Non-Functional Requirements

=== Performance
#req-table(
  [NFR-001], [The system shall respond to 95% of user requests within 2 seconds under normal load],
  [NFR-002], [The system shall support at least 500 concurrent users during a spike in usage, while responding to 95% of requests within 4 seconds.],
  [NFR-003], [The system shall respond to 95% of user request withing 4 seconds under extreme load],
  [NFR-004], [The system shall respond to 95% of user requests within 2 seconds during 1 hour of continuous operation under normal load],
)

=== Security
#req-table(
  [NFR-005], [Request to add, modify or delete data shall always have a Bearer token.],
  [NFR-006], [Passwords shall be stored as an Hash of the original password],
)

// === Reliability and Availability
// #req-table(
//   [NFR-020], [The system shall have an uptime of at least 99.5% per month.], [Medium],
// )

// === Usability
// #req-table(
//   [NFR-030], [New users shall be able to complete core tasks without training.], [Medium],
// )

=== Maintainability
#req-table(
  [NFR-007], [The codebase shall have automated test coverage of at least 70%.],
)

// ============================================================
// 4. Data Requirements
// ============================================================

= Domain
This chapter explains the domain of the API being developed, it will discribe the entities and its relationship with the system.

== Entity relationship
@fig-erd shows the output of the conceptualization of the system's data and the relationships between that data. 

#figure(
  image("uml/db_erd_diagram.png", width: 80%),
  caption: [Database ERD diagram],
) <fig-erd>

The following chapters describe the data shown on the erd diagram.

== User
The user is the core of the API, he can have multiple roles that define what he can or can't do in the system. In essence, the normal User visualizes and interacts with the whole system,
this includes being able to add books onto a whishlist, being also able to add books as being _read_ or _to be read_, and also it can add a review of a given book.

If the user has other roles such as administrator role or author role he can have other functionalities on the API. As a administrator he can remove certain reviews, add books into the system and even approve
author role to be given. Finally, an user that is an author can do all the normal actions of the user but can associate his books to himself. 

== Book
The Book entity is also one of the core parts of the system. They contain information such as the name of the book, the summary, the publisher of the book, the year of release, the number of pages and the isbn.
This entity has a relationship with other major entities, such as the review entity and user. 

== Review
The Review entity is core for the business, as it provides a way for users to submit their opinions and views on the Book they have read, as of now, any user can submit a review, this is because a user might have
the physical book, and might have forgotten to update its status. The entity has a few important fields, like the text, which is the body of the review,
the stars, which is the evaluation the user gave to the book, the time it took to read the book, the date of the review, if the review was deleted
and even if the review was edited.

== UserBook
When a user is interested in a book, there should be a list that allows them to categorize them the way they want. In the current iteration,
the UserBook entity, allows users to insert books they want as a wish, or if they already have and are planning to read it or if they acctually already read it.
The entity it self, contains only three important fields, the book, the user, and the status of that book that the user has defined.

== AuthorBook
All books have an author, and as such, the administrator of the platform has to manage who is the owner of the books when inserting them, inittially they only have the name of the author. But
an author is completely capable of submitting a request to request ownership of that book, that component isn't on the program, but the administrator can define which user is the author of what book through
 the AuthorBook entity. This entity has two important fields, the user and the book, this allows for the connection to be made and to also search all the books an author has.

== BookCategory
Finally, but not less important, is the BookCategory, in essence all books are categorized, they can be themed around SciFi, Fantasy, Romance, Manga and multiple others.
A book can have multiple categories, and that's why it is reserved to a completely devoted entity for this feature.

== Sequence Diagram
Here in @fig-seq-diag-get-reviews is one of the sequence diagrams of that show how an user can get the reviews for a specific book.
#figure(
    image("uml/sequence/Review/get_reviews.svg", width: 80%),
  caption: [Sequence Diagram: Get Reviews],
) <fig-seq-diag-get-reviews>

== Performance Testing

To understand the API's performance, we analyze four key metrics in the table below. 
Throughput measures the volume of successful requests processed per second, indicating overall capacity. 
The 95th percentile response time represents the latency experienced by 95% of users, ignoring extreme outliers. 
Finally, the error rate is the percentage of failed requests, demonstrating overall system reliability.

Drawing from these metrics, we can conclude that the system is highly stable. 
Throughput remained consistent across most tests, and the error rate was effectively zero, proving the API manages its resources efficiently.
We can also observe a clear difference in endpoint weight: the books endpoint handles double the traffic and is significantly faster than the reviews endpoint. 
This is likely because fetching reviews requires complex database joins linking users and books, whereas fetching books is a simpler read.

Furthermore, the system degrades gracefully under stress. 
While response times increase significantly under maximum load, throughput does not collapse, meaning the API slows down rather than breaking entirely. 
The system also demonstrates strong spike recovery; throughput remained high during sudden bursts, and most users continued to experience fast response times. 

Finally, the reviews endpoint is the primary bottleneck. It generated all the errors and hit almost 3s response time for most users while stressed, 
indicating that future scaling efforts should prioritize paginating this specific resource.

#pagebreak()

#table(
  columns: (auto, auto, auto, auto, auto),
  align: (left, center, center, center, center),
  stroke: 0.5pt + gray,
  inset: 4pt,
  
  table.header(
    [*Endpoint*], [*Test Type*], [*Throughput (req/s)*], [*95th Percentile (ms)*], [*Error Rate (%)*]
  ),
  
  // --- GET_BOOKS ---
  table.cell(rowspan: 4)[*GET /api/books*], [Load], [364.02], [348],  [0.00],
  [Spike], [359.23], [174],  [0.00],
  [Soak], [360.89], [511],  [0.00],
  [Stress], [341.92], [1625],  [0.00],
  
  // --- GET_REVIEWS ---
  table.cell(rowspan: 4)[*GET /api/reviews*], [Load], [171.43], [1087],  [0.004],
  [Spike], [171.26], [567],  [0.00],
  [Soak], [170.05], [1718],  [0.00],
  [Stress], [170.26], [2871],  [0.018]
)
// ============================================================
// 6. Appendices
// ============================================================
= Conclusion
== Our API Solution

#show raw: set text(size: 5pt)
#show table: set text(size: 7pt)

#v(0.5em)
#table(
  columns: (auto, auto, 1.8fr, 1.8fr, 1.5fr),
  align: (left, left, left, left, left),
  stroke: 0.5pt + gray,
  inset: 4pt,
   
  table.header(
    [*Method*], [*URI*], [*Request JSON*], [*Response JSON*], [*Description*]
  ),
  
  // --- ADMIN ---
  [PATCH], [/api/admin/block/{id}], 
  [-], 
  [-], 
  [Blocks a user account. Admin only.],
  
  [PATCH], [/api/admin/unblock/{id}], 
  [-], 
  [-], 
  [Unblocks a user account. Admin only.],
  
  // --- AUTH ---
  [POST], [/api/auth/register], 
  [```json
{
  "email": "string",
  "name": "string",
  "yearOfBirth": 0,
  "password": "string"
}
```], 
  [```json
{
  "id": 0,
  "email": "string",
  "name": "string",
  "yearOfBirth": 0
}
```], 
  [Registers a new user.],
  
  [POST], [/api/auth/login], 
  [```json
{
  "email": "string",
  "password": "string"
}
```], 
  [```json
{
  "id": 0,
  "email": "string",
  "name": "string"
}
```], 
  [Authenticates user and sets an HTTP-only JWT cookie.],
  
  [POST], [/api/auth/logout], 
  [-], 
  [-], 
  [Invalidates the current JWT, clearing the cookie.],
  
  [POST], [/api/auth/change-password], 
  [```json
{
  "currentPassword": "string",
  "newPassword": "string"
}
```], 
  [-], 
  [Updates the user's password.],
  
  // --- AUTHORBOOKS ---
  [POST], [/api/author-books/assign], 
  [```json
{
  "userId": 0,
  "bookId": 0
}
```], 
  [-], 
  [Assigns an author role to a user for a specific book. Admin only.],
  
  // --- BOOKS ---
  [POST], [/api/books], 
  [```json
{
  "name": "string",
  "summary": "string",
  "publisher": "string",
  "yearOfRelease": 0,
  "numberOfPage": 0,
  "isbn": 0,
  "categories": ["string"]
}
```], 
  [```json
{
  "id": 0,
  "name": "string",
  "summary": "string",
  "publisher": "string",
  "yearOfRelease": 0,
  "numberOfPage": 0,
  "isbn": 0,
  "categories": ["string"]
}
```], 
  [Creates a new book. Admin only.],
  
  [GET], [/api/books], 
  [-], 
  [```json
[
  {
    "id": 0,
    "name": "string",
    "summary": "string",
    "publisher": "string",
    "yearOfRelease": 0,
    "numberOfPage": 0,
    "isbn": 0,
    "categories": ["string"]
  }
]
```], 
  [Retrieves all books in the catalog.],
  
  [GET], [/api/books/{id}], 
  [-], 
  [```json
{
  "id": 0,
  "name": "string",
  "summary": "string",
  "publisher": "string",
  "yearOfRelease": 0,
  "numberOfPage": 0,
  "isbn": 0,
  "categories": ["string"]
}
```], 
  [Retrieves a specific book by its ID.],
  
  [PUT], [/api/books/{id}], 
  [```json
{
  "name": "string",
  "summary": "string",
  "publisher": "string",
  "yearOfRelease": 0,
  "numberOfPage": 0,
  "isbn": 0
}
```], 
  [```json
{
  "id": 0,
  "name": "string",
  "summary": "string",
  "publisher": "string",
  "yearOfRelease": 0,
  "numberOfPage": 0,
  "isbn": 0,
  "categories": ["string"]
}
```], 
  [Updates an existing book. Admin only.],

  // --- REVIEWS ---
  [GET], [/api/reviews], 
  [-], 
  [```json
[
  {
    "id": 0,
    "text": "string",
    "star": 0,
    "bookId": 0,
    "timeToRead": 0.1,
    "userName": "string",
    "dateOfReview": "datetime"
  }
]
```], 
  [Retrieves all reviews (supports query filters).],
  
  [POST], [/api/reviews], 
  [```json
{
  "bookId": 0,
  "text": "string",
  "star": 0,
  "timeToRead": 0.1
}
```], 
  [```json
{
  "id": 0,
  "text": "string",
  "star": 0,
  "bookId": 0,
  "timeToRead": 0.1,
  "userName": "string",
  "dateOfReview": "datetime"
}
```], 
  [Creates a review for a book.],
  
  [GET], [/api/reviews/{id}], 
  [-], 
  [```json
{
  "id": 0,
  "text": "string",
  "star": 0,
  "bookId": 0,
  "timeToRead": 0.1,
  "userName": "string",
  "dateOfReview": "datetime"
}
```], 
  [Retrieves a specific review by ID.],
  
  [PUT], [/api/reviews/{id}], 
  [```json
{
  "text": "string",
  "star": 0,
  "timeToRead": 0.1
}
```], 
  [```json
{
  "id": 0,
  "text": "string",
  "star": 0,
  "bookId": 0,
  "timeToRead": 0.1,
  "userName": "string",
  "dateOfReview": "datetime"
}
```], 
  [Updates an existing review.],
  
  [DELETE], [/api/reviews/{id}], 
  [-], 
  [-], 
  [Soft-deletes a review.],
  
  // --- USERBOOK ---
  [POST], [/api/UserBook/status], 
  [```json
{
  "bookId": 0,
  "status": "string"
}
```], 
  [```json
"string"
```], 
  [Sets a reading status (Wish, ToRead, Read) for a book.],
  
  [DELETE], [/api/UserBook/status], 
  [```json
{
  "bookId": 0,
  "status": "string"
}
```], 
  [-], 
  [Removes a reading status from a book.],
  
  [GET], [/api/UserBook/wish], 
  [-], 
  [```json
"Array<Book>"
```], 
  [Retrieves all books wishlisted by the current user.],
  
  [GET], [/api/UserBook/read], 
  [-], 
  [```json
"Array<Book>"
```], 
  [Retrieves all books marked as read by the current user.],
  
  [GET], [/api/UserBook/toread], 
  [-], 
  [```json
"Array<Book>"
```], 
  [Retrieves all books marked as 'to read' by the current user.],
  
  // --- USERS ---
  [PUT], [/api/users/me], 
  [```json
{
  "name": "string",
  "email": "string",
  "yearOfBirth": 0
}
```], 
  [```json
{
  "id": 0,
  "email": "string",
  "name": "string"
}
```], 
  [Updates the current user's profile information.]
)


== Future Iterations

The project as of now is still a slim MVP, which still requires more features for it to become a robust well-rounded solution. In the list below we detail important upcoming features and improvements:
- *Pagination:* As the database grows with new book, reviews and users, the lack of pagination becomes a bottleneck to the response time of any of the GET all methods.
- *Author/Publisher adding their books:* Currently we have no workflow that allows an author to add their books. We will create a workflow that allows a verified published to create a User account which is the author of any books. A list which only the publisher can update
- *Co-authors:* Currently we do not allow a book to have more than one author. We will add this as the project grows - so that in combination with the feature above two authors from a Publisher can check their reviews and books independelty.
- *Frontend:* Our product is simply the API itself, however we are contemplating, in the future, creating a modern web-based frontend that will act as the frontdoor to our API. Nevertheless, our API will remain accessable to those whose access has been granted after duefull acquisition.
- *JWE:* Our Authentication can be improved with the usage of JWE, so that the token at rest in the browser is encrypted.

== Our Final Input

As a whole we think that we have accomplished what was asked and predetermined in our use cases and requisites. Of course the previous subchapter highlights that the API can execute much more than it currently does, and that some technical aspects can and should be improved.
Nevertheless, the reality is that for some of us this was the first time working with ASP.NET and C\#, and to others the first time buidling an REST API - so all in all we believe that the working product is adequate for what was requested.

// ============================================================
// 6. Appendices
// ============================================================
#pagebreak()
= Appendices
// --- AUTH ---

Here in @fig-seq-diag-block-user is the sequence diagram showing how an Administrator can block a user.
#figure(
  image("uml/sequence/Auth/block_user.svg", width: 80%),
  caption: [Sequence diagram: Block User],
) <fig-seq-diag-block-user>
#pagebreak()
Here in @fig-seq-diag-login is the sequence diagram showing how a user logs into the system.
#figure(
  image("uml/sequence/Auth/login.svg", width: 80%),
  caption: [Sequence diagram: User Login],
) <fig-seq-diag-login>
#pagebreak()
Here in @fig-seq-diag-register is the sequence diagram showing how a new user registers an account.
#figure(
  image("uml/sequence/Auth/register.svg", width: 80%),
  caption: [Sequence diagram: User Registration],
) <fig-seq-diag-register>
#pagebreak()
// --- AUTHORBOOK ---

Here in @fig-seq-diag-assign-author is the sequence diagram showing how an Administrator assigns an author to a specific book.
#figure(
  image("uml/sequence/AuthorBook/assign.svg", width: 80%),
  caption: [Sequence diagram: Assign Author to Book],
) <fig-seq-diag-assign-author>
#pagebreak()
// --- BOOK ---

Here in @fig-seq-diag-create-book is the sequence diagram showing how an Administrator creates a new book.
#figure(
  image("uml/sequence/Book/create_book.svg", width: 80%),
  caption: [Sequence diagram: Create Book],
) <fig-seq-diag-create-book>
#pagebreak()
// --- REVIEW ---

Here in @fig-seq-diag-create-review is the sequence diagram showing how a user creates a review for a book.
#figure(
  image("uml/sequence/Review/create_review.svg", width: 80%),
  caption: [Sequence diagram: Create Review],
) <fig-seq-diag-create-review>
#pagebreak()

// --- USERBOOK ---

Here in @fig-seq-diag-get-status is the sequence diagram showing how a user retrieves their reading status for books (Wish, Read, To Read).
#figure(
  image("uml/sequence/UserBook/get_status.svg", width: 80%),
  caption: [Sequence diagram: Get Book Status],
) <fig-seq-diag-get-status>
#pagebreak()
Here in @fig-seq-diag-status-delete is the sequence diagram showing how a user removes a status from a book in their library.
#figure(
  image("uml/sequence/UserBook/status_delete.svg", width: 80%),
  caption: [Sequence diagram: Remove Book Status],
) <fig-seq-diag-status-delete>
#pagebreak()
Here in @fig-seq-diag-status-post is the sequence diagram showing how a user sets or updates a status for a book.
#figure(
  image("uml/sequence/UserBook/status_post.svg", width: 80%),
  caption: [Sequence diagram: Set Book Status],
) <fig-seq-diag-status-post>
)
