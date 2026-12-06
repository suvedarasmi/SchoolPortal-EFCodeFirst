# Accepted Web App 2 improvements

This package is based on the existing Web App 2 Code First implementation. It selectively adopts the reviewed improvements from the proposed corrected package while preserving the existing EF Core Code First migration/database workflow and using User Secrets for credentials.

Accepted:
- Readable formatting for backend and React source files.
- Registration uses one Designation dropdown (Student/Teacher); backend derives Role from Designation.
- Auth controller returns controlled 400/409/401/500 responses.
- Records controller validates IDs, handles missing records and logs database failures as HTTP 500.
- Axios request interceptor attaches the JWT.
- Axios response interceptor clears the session on 401 from protected API routes and dispatches `auth:unauthorized`; failed login 401 is not treated as an expired session.
- React app listens for unauthorized-session events and redirects to sign-in.
- Expanded xUnit/Moq backend coverage, including controller failure and role-attribute tests.
- Expanded Jest/React Testing Library coverage, including login, registration, API client/interceptors and role-specific application rendering.
- Six Selenium browser tests, including login/JWT session validation and both registration roles.
- Jest CommonJS configuration avoids the Axios ESM import issue; Vite config uses `.mjs`.
- Updated README and assignment coverage documentation.

Not adopted:
- Committing `appsettings.Development.json` with a development JWT signing key. Real keys remain in User Secrets and the file is ignored.
- Any change from EF Core Code First to DB First. Web App 2 remains Code First.
- Replacing the existing Git history or remote. This archive contains source files only; it does not contain `.git`.

Verification:
- The frontend test suite and production build are run in the available Node environment when possible.
- .NET build/tests and Selenium require the user's Windows environment with .NET SDK, SQL Server, Visual Studio/IIS Express and Chrome; they are not represented as passed unless executed there.
