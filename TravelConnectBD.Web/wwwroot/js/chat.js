// Shared chat behaviour for the inbox and group chat.
// Uses SignalR for instant real-time push with a light fallback poll.
(function () {
    function escapeHtml(text) {
        const div = document.createElement('div');
        div.textContent = text ?? '';
        return div.innerHTML;
    }

    window.initChat = function (opts) {
        const box = document.getElementById(opts.boxId);
        const form = document.getElementById(opts.formId);
        if (!box) return;

        let lastKey = box.dataset.lastKey || '';
        const scrollToEnd = () => { box.scrollTop = box.scrollHeight; };
        const nearEnd = () => box.scrollHeight - box.scrollTop - box.clientHeight < 80;
        scrollToEnd();

        function appendOrRender(msg) {
            const emptyHint = box.querySelector('.chat-hint');
            if (emptyHint) emptyHint.remove();

            const stick = nearEnd() || msg.senderId === opts.currentUserId;
            const mine = msg.senderId === opts.currentUserId;
            const lastMsgEl = box.lastElementChild;
            const lastSenderId = lastMsgEl ? parseInt(lastMsgEl.dataset.senderId || '0', 10) : 0;
            const showName = opts.showNames && !mine && msg.senderId !== lastSenderId;

            const div = document.createElement('div');
            div.className = `msg ${mine ? 'mine' : 'theirs'}`;
            div.dataset.senderId = String(msg.senderId);
            div.innerHTML = `<div class="bubble">
                ${showName ? `<div class="msg-name">${escapeHtml(msg.sender)}</div>` : ''}
                <div class="msg-text">${escapeHtml(msg.content)}</div>
                <div class="msg-time">${escapeHtml(msg.time)}</div>
            </div>`;
            box.appendChild(div);
            if (stick) scrollToEnd();
        }

        function render(msgs) {
            if (!msgs.length) return;
            const key = msgs.length + ':' + msgs[msgs.length - 1].id;
            if (key === lastKey) return;
            const stick = nearEnd();
            lastKey = key;
            let prevSender = null;
            box.innerHTML = msgs.map(m => {
                const showName = opts.showNames && !m.mine && m.senderId !== prevSender;
                prevSender = m.senderId;
                return `<div class="msg ${m.mine ? 'mine' : 'theirs'}" data-sender-id="${m.senderId}">
                    <div class="bubble">
                        ${showName ? `<div class="msg-name">${escapeHtml(m.sender)}</div>` : ''}
                        <div class="msg-text">${escapeHtml(m.content)}</div>
                        <div class="msg-time">${escapeHtml(m.time)}</div>
                    </div>
                </div>`;
            }).join('');
            if (stick) scrollToEnd();
        }

        async function poll() {
            if (document.hidden) return;
            try {
                const res = await fetch(opts.pollUrl, { headers: { 'Accept': 'application/json' } });
                if (res.ok) render(await res.json());
            } catch { /* offline for a moment */ }
        }

        // Wire up SignalR real-time listeners
        const hub = window.tcSignalR;
        if (hub) {
            if (opts.mode === 'direct') {
                hub.on('ReceiveDirectMessage', (m) => {
                    const matches = (m.senderId === opts.friendId && m.receiverId === opts.currentUserId) ||
                                    (m.senderId === opts.currentUserId && m.receiverId === opts.friendId);
                    if (matches) appendOrRender(m);
                });
            } else if (opts.mode === 'group' && opts.groupId) {
                const joinGroup = () => hub.invoke('JoinGroupChat', opts.groupId).catch(() => {});
                if (hub.state === 'Connected') joinGroup();
                hub.onreconnected(joinGroup);
                if (window.tcSignalRReady) window.tcSignalRReady.then(joinGroup);

                hub.on('ReceiveGroupMessage', (m) => {
                    if (m.groupId === opts.groupId) appendOrRender(m);
                });
            }
        }

        if (form) {
            const input = form.querySelector('[name="content"]');
            const status = form.querySelector('.chat-status');
            form.addEventListener('submit', async (e) => {
                e.preventDefault();
                if (!input.value.trim()) {
                    if (status) status.textContent = 'Write a message first.';
                    input.focus();
                    return;
                }
                const button = form.querySelector('button[type="submit"]');
                button.disabled = true;
                try {
                    const res = await fetch(opts.sendUrl, { method: 'POST', body: new FormData(form) });
                    const data = res.ok ? await res.json() : { ok: false, error: 'Message not sent. Check your connection and try again.' };
                    if (data.ok) {
                        input.value = '';
                        if (status) status.textContent = '';
                        if (!hub || hub.state !== 'Connected') await poll();
                        scrollToEnd();
                    } else if (status) {
                        status.textContent = data.error || 'Message not sent.';
                    }
                } finally {
                    button.disabled = false;
                    input.focus();
                }
            });
            input.addEventListener('input', () => { if (status) status.textContent = ''; });
        }

        setInterval(poll, opts.intervalMs || 15000);
        document.addEventListener('visibilitychange', () => { if (!document.hidden) poll(); });
    };
})();
