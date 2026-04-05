const API_KEY = "AIzaSyDySEZMcxolA8kI5uGBlE0pPrQSvDGwiQI"; 
const MODEL = "gemini-2.5-flash";

const chatButton = document.getElementById('chatButton');
const chatWindow = document.getElementById('chatWindow');
const closeBtn = document.getElementById('closeBtn');
const chatBody = document.getElementById('chatBody');
const chatInput = document.getElementById('chatInput');
const sendBtn = document.getElementById('sendBtn');
const quickButtons = document.querySelectorAll('.quick-btn');

let isFirstMessage = true;

// Toggle chat
chatButton.onclick = () => {
    chatWindow.classList.toggle('active');
    chatButton.classList.toggle('active');

    if (chatWindow.classList.contains('active')) {
        chatButton.innerHTML = '<i class="fas fa-times"></i>';
        document.querySelector('.notification-badge')?.remove();

        if (isFirstMessage) {
            setTimeout(() => {
                addBotMessage("Chào bạn! 😊 Tôi có thể giúp gì?");
                isFirstMessage = false;
            }, 500);
        }
    } else {
        chatButton.innerHTML = '<i class="fas fa-comments"></i>';
    }
};

closeBtn.onclick = () => {
    chatWindow.classList.remove('active');
    chatButton.classList.remove('active');
    chatButton.innerHTML = '<i class="fas fa-comments"></i>';
};

// Quick buttons
quickButtons.forEach(btn => {
    btn.onclick = () => sendMessage(btn.dataset.question);
});

// Send
sendBtn.onclick = () => {
    if (chatInput.value.trim()) {
        sendMessage(chatInput.value.trim());
    }
};

chatInput.onkeypress = (e) => {
    if (e.key === 'Enter' && chatInput.value.trim()) {
        sendMessage(chatInput.value.trim());
    }
};

async function sendMessage(message) {
    addUserMessage(message);
    chatInput.value = '';

    const typing = showTyping();
    const response = await getAIResponse(message);
    typing.remove();
    addBotMessage(response);
}

function addUserMessage(msg) {
    chatBody.innerHTML += `<div class="message user-message"><div class="message-content">${escapeHtml(msg)}</div></div>`;
    chatBody.scrollTop = chatBody.scrollHeight;
}

function addBotMessage(msg) {
    const formatted = msg.replace(/\*\*(.+?)\*\*/g, '<strong>$1</strong>').replace(/\n/g, '<br>');
    chatBody.innerHTML += `<div class="message bot-message"><div class="message-content">${formatted}</div></div>`;
    chatBody.scrollTop = chatBody.scrollHeight;
}

function showTyping() {
    const div = document.createElement('div');
    div.className = 'message bot-message';
    div.innerHTML = '<div class="typing-indicator"><div class="typing-dot"></div><div class="typing-dot"></div><div class="typing-dot"></div></div>';
    chatBody.appendChild(div);
    chatBody.scrollTop = chatBody.scrollHeight;
    return div;
}

async function getAIResponse(userMessage) {
    const prompt = `Bạn là trợ lý AI về thiện nguyện trên nền tảng "Little Share".
    
BẠN CHỈ TRẢ LỜI về:
- Cách tham gia chiến dịch thiện nguyện
- Quyên góp (đồ dùng, tiền)
- Điểm thưởng và cách đổi quà
- Các loại chiến dịch: giáo dục, y tế, môi trường, nấu ăn, khẩn cấp

Phong cách: Thân thiện, Gen Z, ngắn gọn (3-5 câu), dùng emoji phù hợp.

Người dùng hỏi: "${userMessage}"`;

    try {
        const res = await fetch(`https://generativelanguage.googleapis.com/v1/models/${MODEL}:generateContent?key=${API_KEY}`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({
                contents: [{ role: 'user', parts: [{ text: prompt }] }]
            })
        });

        const data = await res.json();
        return data.candidates[0].content.parts[0].text || "Xin lỗi, tôi gặp vấn đề. Thử lại nhé! 😊";
    } catch {
        return "Không thể kết nối. Vui lòng thử lại! 🙏";
    }
}

function escapeHtml(text) {
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
}