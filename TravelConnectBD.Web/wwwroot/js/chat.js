// Shared chat behaviour for the inbox and group chat.
// - polls for new messages and only redraws when something changed
// - keeps the view pinned to the newest message unless the reader scrolled up
// - sends without reloading the page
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
                return `<div class="msg ${m.mine ? 'mine' : 'theirs'}">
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
            } catch { /* offline for a moment; try again next tick */ }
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
                        await poll();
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

        setInterval(poll, opts.intervalMs || 3000);
        document.addEventListener('visibilitychange', () => { if (!document.hidden) poll(); });
    };
})();
