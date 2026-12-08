using Xerxes;

OllamaHandler handler = new();

handler.CreateChat();

while (true)
{
    bool shouldExit = await handler.Update();
    if (shouldExit) break;
}
