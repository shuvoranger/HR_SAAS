// Shared admin sidebar functionality
function initAdminSidebar() {
  const currentPath = window.location.pathname;
  const activeNav = sessionStorage.getItem('activeNavItem');
  
  // Update active nav item
  document.querySelectorAll('.nav-item').forEach(item => {
    item.classList.remove('active');
    const href = item.getAttribute('href');
    
    if (activeNav && href === activeNav) {
      item.classList.add('active');
    } else if (currentPath.includes('admin-dashboard') && item.textContent.includes('Overview')) {
      item.classList.add('active');
    } else if (href && currentPath.includes(href.replace('/html/', '').replace('.html', ''))) {
      item.classList.add('active');
    }
  });
}

function handleNavClick(event, element) {
  // Store active state in sessionStorage
  const href = element.getAttribute('href');
  if (href && href !== '#') {
    sessionStorage.setItem('activeNavItem', href);
  }
  // Allow default navigation
  return true;
}

function showAIHelp() {
  // Create AI Help modal or panel
  const aiHelpModal = document.getElementById('aiHelpModal');
  if (aiHelpModal) {
    aiHelpModal.classList.add('show');
  } else {
    createAIHelpModal();
  }
}

function createAIHelpModal() {
  const modal = document.createElement('div');
  modal.id = 'aiHelpModal';
  modal.className = 'modal';
  modal.innerHTML = `
    <div class="modal-content" style="max-width: 600px;">
      <div class="modal-header">
        <h3>AI Help Assistant</h3>
        <span class="close" onclick="closeAIHelp()">&times;</span>
      </div>
      <div style="padding: 20px;">
        <div style="margin-bottom: 20px;">
          <p style="color: #666; margin-bottom: 15px;">Ask me anything about the HR system configuration and management.</p>
          <textarea id="aiHelpQuestion" placeholder="Type your question here..." style="width: 100%; padding: 12px; border: 1px solid #ddd; border-radius: 6px; min-height: 100px; font-family: inherit; resize: vertical;"></textarea>
        </div>
        <div id="aiHelpResponse" style="background: #f8f9fa; padding: 15px; border-radius: 6px; margin-bottom: 15px; min-height: 100px; display: none;">
          <p style="color: #333;"></p>
        </div>
        <div style="display: flex; gap: 10px;">
          <button class="btn btn-primary" onclick="askAIHelp()">Ask Question</button>
          <button class="btn btn-secondary" onclick="closeAIHelp()">Close</button>
        </div>
      </div>
    </div>
  `;
  document.body.appendChild(modal);
  modal.classList.add('show');
}

function askAIHelp() {
  const question = document.getElementById('aiHelpQuestion').value;
  const responseDiv = document.getElementById('aiHelpResponse');
  
  if (!question.trim()) {
    alert('Please enter a question');
    return;
  }
  
  responseDiv.style.display = 'block';
  responseDiv.querySelector('p').textContent = 'Thinking...';
  
  // Simulate AI response (in production, this would call an AI API)
  setTimeout(() => {
    const responses = {
      'user': 'To manage users, go to User Management. You can create roles, assign permissions, and configure who can approve attendance and leave requests.',
      'attendance': 'Attendance configuration allows you to enable/disable attendance features, set work schedules, configure overtime calculations, and set regions.',
      'leave': 'Leave management lets you configure leave types, policies, approval workflows, and holiday calendars by region.',
      'holiday': 'Holiday configuration is in the Leave Management section. You can add holidays by region and mark them as recurring.',
      'default': 'I can help you with:\n- User and role management\n- Attendance configuration\n- Leave policies and workflows\n- Holiday management\n- System settings\n\nWhat would you like to know more about?'
    };
    
    const lowerQuestion = question.toLowerCase();
    let answer = responses.default;
    
    if (lowerQuestion.includes('user') || lowerQuestion.includes('role') || lowerQuestion.includes('permission')) {
      answer = responses.user;
    } else if (lowerQuestion.includes('attendance') || lowerQuestion.includes('time') || lowerQuestion.includes('check')) {
      answer = responses.attendance;
    } else if (lowerQuestion.includes('leave') && !lowerQuestion.includes('holiday')) {
      answer = responses.leave;
    } else if (lowerQuestion.includes('holiday') || lowerQuestion.includes('holiday')) {
      answer = responses.holiday;
    }
    
    responseDiv.querySelector('p').textContent = answer;
  }, 1000);
}

function closeAIHelp() {
  const modal = document.getElementById('aiHelpModal');
  if (modal) {
    modal.classList.remove('show');
  }
}

// Sidebar HTML template
function getSidebarHTML() {
  return `
    <div class="sidebar">
      <div class="sidebar-section">
        <h3>Dashboard</h3>
        <a href="/html/admin-dashboard.html" class="nav-item" onclick="handleNavClick(event, this)">
          <div class="nav-item-icon">📊</div>
          <span>Overview</span>
        </a>
      </div>
      
      <div class="sidebar-section">
        <h3>System Configuration</h3>
        <a href="/html/user-management.html" class="nav-item" onclick="handleNavClick(event, this)">
          <div class="nav-item-icon">👥</div>
          <span>User Management</span>
        </a>
        <a href="/html/attendance-config.html" class="nav-item" onclick="handleNavClick(event, this)">
          <div class="nav-item-icon">⏰</div>
          <span>Attendance Config</span>
        </a>
        <a href="/html/leave-config.html" class="nav-item" onclick="handleNavClick(event, this)">
          <div class="nav-item-icon">📋</div>
          <span>Leave Management</span>
        </a>
        <a href="/html/leave-config.html#holidays" class="nav-item" onclick="handleNavClick(event, this)">
          <div class="nav-item-icon">🎉</div>
          <span>Holiday Config</span>
        </a>
        <a href="#" class="nav-item" onclick="handleNavClick(event, this)">
          <div class="nav-item-icon">📊</div>
          <span>Reports & Analytics</span>
        </a>
        <a href="#" class="nav-item" onclick="handleNavClick(event, this)">
          <div class="nav-item-icon">🔒</div>
          <span>Security Settings</span>
        </a>
        <a href="#" class="nav-item" onclick="handleNavClick(event, this)">
          <div class="nav-item-icon">🌐</div>
          <span>System Settings</span>
        </a>
        <a href="#" class="nav-item" onclick="handleNavClick(event, this); showAIHelp(); return false;">
          <div class="nav-item-icon">🤖</div>
          <span>AI Help</span>
        </a>
      </div>
    </div>
  `;
}

// Sidebar CSS
function getSidebarCSS() {
  return `
    .container {
      display: flex;
      max-width: 1600px;
      margin: 0 auto;
      padding: 0;
      min-height: calc(100vh - 80px);
    }
    .sidebar {
      width: 280px;
      background: white;
      box-shadow: 2px 0 8px rgba(0,0,0,0.1);
      padding: 20px 0;
      position: sticky;
      top: 0;
      height: calc(100vh - 80px);
      overflow-y: auto;
    }
    .sidebar-section {
      margin-bottom: 30px;
    }
    .sidebar-section h3 {
      color: #667eea;
      font-size: 14px;
      font-weight: 600;
      text-transform: uppercase;
      letter-spacing: 0.5px;
      padding: 0 20px;
      margin-bottom: 10px;
    }
    .nav-item {
      display: flex;
      align-items: center;
      padding: 12px 20px;
      color: #333;
      text-decoration: none;
      transition: all 0.3s;
      border-left: 3px solid transparent;
    }
    .nav-item:hover {
      background: #f8f9fa;
      border-left-color: #667eea;
    }
    .nav-item.active {
      background: linear-gradient(90deg, rgba(102, 126, 234, 0.1) 0%, transparent 100%);
      border-left-color: #667eea;
      color: #667eea;
      font-weight: 600;
    }
    .nav-item-icon {
      width: 24px;
      height: 24px;
      margin-right: 12px;
      display: flex;
      align-items: center;
      justify-content: center;
      font-size: 18px;
    }
    .main-content {
      flex: 1;
      padding: 30px;
      overflow-y: auto;
    }
    .modal {
      display: none;
      position: fixed;
      z-index: 1000;
      left: 0;
      top: 0;
      width: 100%;
      height: 100%;
      background: rgba(0,0,0,0.5);
    }
    .modal.show {
      display: flex;
      align-items: center;
      justify-content: center;
    }
    .modal-content {
      background: white;
      padding: 30px;
      border-radius: 12px;
      max-width: 600px;
      width: 90%;
      max-height: 90vh;
      overflow-y: auto;
    }
    .modal-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 20px;
    }
    .modal-header h3 {
      margin: 0;
      color: #333;
    }
    .close {
      font-size: 28px;
      font-weight: bold;
      cursor: pointer;
      color: #999;
    }
    .close:hover {
      color: #333;
    }
    .btn {
      padding: 10px 20px;
      border: none;
      border-radius: 6px;
      cursor: pointer;
      font-size: 14px;
      font-weight: 500;
      transition: all 0.3s;
    }
    .btn-primary {
      background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
      color: white;
    }
    .btn-secondary {
      background: #6c757d;
      color: white;
    }
    @media (max-width: 768px) {
      .container {
        flex-direction: column;
      }
      .sidebar {
        width: 100%;
        height: auto;
        position: relative;
        box-shadow: 0 2px 8px rgba(0,0,0,0.1);
      }
      .main-content {
        padding: 20px;
      }
    }
  `;
}
