# Keep this tag equal to the Microsoft.Playwright version in the test project.
FROM mcr.microsoft.com/playwright/dotnet:v1.66.1-noble

WORKDIR /work
COPY . .
RUN dotnet build

# The image has Chromium, Firefox and WebKit, but not Edge.
RUN pwsh tests/Playground.Tests/bin/Debug/net10.0/playwright.ps1 install --with-deps msedge

# docker build -t playground .
# docker run --rm --init --ipc=host playground --filter "FullyQualifiedName~Week1"
ENTRYPOINT ["dotnet", "test", "--no-build"]
