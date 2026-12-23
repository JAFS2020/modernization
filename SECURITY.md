# Security

## Protections

- The public page is plain files: no server, account or real data. Its content policy allows each script by its hash.
- The API checks every field, uses parameters in every query and limits the size of the requests.
- The old page signs its ViewState and ties each form to its visitor.
- Versions are locked. The build stops if a package has a known vulnerability. Installation scripts do not run.
- GitHub Actions are pinned to full commit hashes and receive only the permissions they need.

## Accepted risks

- **Medium:** the API has no login. It refuses to start outside development, and it is not deployed.
- **Low:** the old page keeps the limits of its time. It is here to be replaced and only runs in tests.
- **Low:** GitHub Pages does not allow custom headers, so another site could show this page in a frame. There is nothing of value to misuse.

## Report a problem

Use **Security > Report a vulnerability** in this repository. Please do not open a public issue.
