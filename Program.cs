using Xerxes;

OllamaHandler handler = new();

await handler.CreateChat();

while (true)
{
    bool shouldExit = await handler.Update();
    if (shouldExit) break;
}
