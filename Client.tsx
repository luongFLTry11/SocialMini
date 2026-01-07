"use client";

import { useState } from "react";

type ApiResult = {
  status?: string;
  id?: string;
};

export default function SocialMiniClient() {
  const [status, setStatus] = useState<string>("Ready");

  const callApi = async (path: string, payload: Record<string, unknown>) => {
    setStatus("Working...");
    const response = await fetch(path, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(payload),
    });
    const data = (await response.json()) as ApiResult;
    setStatus(`Done: ${JSON.stringify(data)}`);
  };

  return (
    <main style={{ maxWidth: 900, margin: "0 auto", fontFamily: "system-ui" }}>
      <h1>SocialMini</h1>
      <p>Next.js client sample for friend requests, messages, groups, posts, calls, and live streams.</p>

      <section>
        <h2>Friend Request</h2>
        <button
          onClick={() =>
            callApi("/friends/request", {
              requesterId: "00000000-0000-0000-0000-000000000001",
              targetId: "00000000-0000-0000-0000-000000000002",
            })
          }
        >
          Send Friend Request
        </button>
      </section>

      <section>
        <h2>Message + Reaction</h2>
        <button
          onClick={() =>
            callApi("/messages", {
              senderId: "00000000-0000-0000-0000-000000000001",
              recipientId: "00000000-0000-0000-0000-000000000002",
              content: "Hello from SocialMini!",
              reactions: [{ userId: "00000000-0000-0000-0000-000000000002", emoji: "👍" }],
            })
          }
        >
          Send Message
        </button>
      </section>

      <section>
        <h2>Create Group</h2>
        <button
          onClick={() =>
            callApi("/groups", {
              name: "Mini Squad",
              memberIds: [
                "00000000-0000-0000-0000-000000000001",
                "00000000-0000-0000-0000-000000000002",
              ],
            })
          }
        >
          Create Group
        </button>
      </section>

      <section>
        <h2>Post + Media</h2>
        <button
          onClick={() =>
            callApi("/posts", {
              authorId: "00000000-0000-0000-0000-000000000001",
              content: "New status update with photo",
              mediaUrls: ["https://example.com/photo.jpg"],
              reactions: [{ userId: "00000000-0000-0000-0000-000000000002", emoji: "❤️" }],
            })
          }
        >
          Create Post
        </button>
      </section>

      <section>
        <h2>Mute Notifications</h2>
        <button
          onClick={() =>
            callApi("/notifications/preferences", {
              userId: "00000000-0000-0000-0000-000000000001",
              muteMessages: true,
            })
          }
        >
          Mute Message Notifications
        </button>
      </section>

      <section>
        <h2>Calls & Live Stream</h2>
        <button
          onClick={() =>
            callApi("/calls", {
              hostId: "00000000-0000-0000-0000-000000000001",
              participantIds: ["00000000-0000-0000-0000-000000000002"],
              isGroupCall: false,
            })
          }
        >
          Start 1:1 Call
        </button>
        <button
          onClick={() =>
            callApi("/live-streams", {
              hostId: "00000000-0000-0000-0000-000000000001",
              title: "Weekly Live Stream",
              isLive: true,
            })
          }
        >
          Start Live Stream
        </button>
      </section>

      <footer style={{ marginTop: 24 }}>
        <strong>Status:</strong> {status}
      </footer>
    </main>
  );
}
