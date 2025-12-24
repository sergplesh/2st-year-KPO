let currentTasks = [];
let currentCategories = [];
let currentFilter = 'all';
let editingTaskId = null;
let currentUser = null;
let authToken = null;

// Инициализация приложения
document.addEventListener('DOMContentLoaded', function () {
    initEventListeners();
    checkAuth();
});

// Проверка аутентификации
async function checkAuth() {
    const token = localStorage.getItem('authToken');
    if (token) {
        try {
            authToken = token;
            currentUser = JSON.parse(localStorage.getItem('user'));
            updateUIAfterAuth();
            await loadData();
        } catch (error) {
            console.error('Auth error:', error);
            logout();
        }
    } else {
        document.getElementById('auth-modal').style.display = 'flex';
    }
}

// Обновление интерфейса после аутентификации
function updateUIAfterAuth() {
    document.getElementById('user-panel').style.display = 'flex';
    document.getElementById('username-display').textContent = currentUser.username;
    document.getElementById('auth-modal').style.display = 'none';
}

// Загрузка данных
async function loadData() {
    try {
        await loadCategories();
        await loadTasks();
    } catch (error) {
        console.error('Ошибка загрузки данных:', error);
        alert('Не удалось загрузить данные. Пожалуйста, обновите страницу.');
    }
}

// Аутентификация
async function login() {
    const username = document.getElementById('login-username').value.trim();
    const password = document.getElementById('login-password').value;

    if (!username || !password) {
        alert('Введите логин и пароль');
        return;
    }

    const authLoading = document.getElementById('auth-loading');
    if (authLoading) authLoading.style.display = 'block';

    try {
        const response = await fetch('/api/Auth/login', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({
                username: username,
                password: password
            })
        });

        if (!response.ok) {
            const error = await response.json();
            throw new Error(error || 'Ошибка входа');
        }

        const data = await response.json();
        authToken = data.token;
        currentUser = { username: data.username };

        localStorage.setItem('authToken', authToken);
        localStorage.setItem('user', JSON.stringify(currentUser));

        // Закрываем модальное окно только при успехе
        document.getElementById('auth-modal').style.display = 'none';

        updateUIAfterAuth();
        await loadData();
    } catch (error) {
        console.error('Login error:', error);
        alert(error.message || 'Ошибка входа');
    } finally {
        if (authLoading) authLoading.style.display = 'none';
    }
}

async function register() {
    const username = document.getElementById('register-username').value.trim();
    const password = document.getElementById('register-password').value;
    const confirmPassword = document.getElementById('register-confirm-password').value;

    if (!username || !password) {
        alert('Введите логин и пароль');
        return;
    }

    if (password !== confirmPassword) {
        alert('Пароли не совпадают');
        return;
    }

    try {
        const response = await fetch('/api/Auth/register', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'Accept': 'application/json'
            },
            body: JSON.stringify({
                username: username,
                password: password,
                confirmPassword: confirmPassword
            })
        });

        const responseText = await response.text();
        let responseData;

        try {
            responseData = JSON.parse(responseText);
        } catch {
            throw new Error(`Неожиданный ответ сервера: ${responseText.substring(0, 100)}...`);
        }

        if (!response.ok) {
            const errorMessage = responseData.Message ||
                responseData.message ||
                (responseData.errors ? responseData.errors.join(', ') : 'Ошибка регистрации');
            throw new Error(errorMessage);
        }

        authToken = responseData.token;
        currentUser = { username: responseData.username };

        localStorage.setItem('authToken', authToken);
        localStorage.setItem('user', JSON.stringify(currentUser));

        // Закрываем модальное окно ТОЛЬКО при успешной регистрации
        document.getElementById('auth-modal').style.display = 'none';

        updateUIAfterAuth();
        await loadData();
    } catch (error) {
        console.error('Register error:', error);
        alert(error.message || 'Ошибка регистрации');
        // Не закрываем модальное окно при ошибке
    }
}

window.addEventListener('click', function (event) {
    if (event.target === document.getElementById('edit-modal')) {
        document.getElementById('edit-modal').style.display = 'none';
    }
    if (event.target === document.getElementById('edit-category-modal')) {
        document.getElementById('edit-category-modal').style.display = 'none';
    }
});

function logout() {
    authToken = null;
    currentUser = null;
    currentTasks = [];
    currentCategories = [];

    localStorage.removeItem('authToken');
    localStorage.removeItem('user');

    document.getElementById('auth-modal').style.display = 'flex';
    document.getElementById('user-panel').style.display = 'none';
    document.getElementById('task-list').innerHTML = '';
    document.getElementById('category-list').innerHTML = '';
}

// Загрузка категорий
async function loadCategories() {
    try {
        const response = await fetch('/api/Categories', {
            headers: {
                'Authorization': `Bearer ${authToken}`
            }
        });

        if (!response.ok) throw new Error('Ошибка загрузки категорий');

        currentCategories = await response.json();
        renderCategories();
        populateCategoryDropdowns();
    } catch (error) {
        console.error('Error loading categories:', error);
        throw error;
    }
}

// Загрузка задач
async function loadTasks() {
    try {
        let url = '/api/TodoItems';
        if (currentFilter === 'active') url += '?isComplete=false';
        else if (currentFilter === 'completed') url += '?isComplete=true';

        const response = await fetch(url, {
            headers: {
                'Authorization': `Bearer ${authToken}`
            }
        });

        if (!response.ok) throw new Error('Ошибка загрузки задач');

        currentTasks = await response.json();
        renderTasks();
        updateStats();
        updateActiveFilterButton();
    } catch (error) {
        console.error('Ошибка:', error);
        alert('Не удалось загрузить задачи. Пожалуйста, обновите страницу.');
    }
}

// Отображение категорий
function renderCategories() {
    const container = document.getElementById('category-list');
    container.innerHTML = currentCategories.map(category => `
        <li class="category-item">
            <span title="${category.title}">${truncateText(category.title)}</span>
            <div class="category-actions">
                <button class="btn-icon" onclick="startEditCategory(${category.id})">
                    <i class="fas fa-edit"></i>
                </button>
                <button class="btn-icon" onclick="confirmDeleteCategory(${category.id})">
                    <i class="fas fa-trash"></i>
                </button>
            </div>
        </li>
    `).join('');
}

// Отображение задач
function renderTasks() {
    const container = document.getElementById('task-list');
    container.innerHTML = currentTasks.map(task => {
        // Находим категорию в обновленном списке
        const category = currentCategories.find(c => c.id === task.categoryId);
        const categoryTitle = category ? category.title : 'Без категории';

        return `
        <tr>
            <td>
                <div class="task-status ${task.isComplete ? 'completed' : ''}" 
                     onclick="toggleTaskStatus(${task.id}, ${!task.isComplete})">
                    ${task.isComplete ? '✓' : ''}
                </div>
            </td>
            <td>${task.name}</td>
            <td>${categoryTitle}</td>
            <td class="task-actions">
                <button class="btn-icon" onclick="openEditTaskModal(${task.id})">
                    <i class="fas fa-edit"></i> Изменить
                </button>
                <button class="btn-icon" onclick="confirmDeleteTask(${task.id})">
                    <i class="fas fa-trash"></i> Удалить
                </button>
            </td>
        </tr>
        `;
    }).join('');
}

// Сокращение длинного текста
function truncateText(text, maxLength = 20) {
    if (!text) return '';
    if (text.length > maxLength) {
        return text.substring(0, maxLength) + '...';
    }
    return text;
}

// Заполнение выпадающих списков категорий
function populateCategoryDropdowns() {
    const selects = [
        document.getElementById('task-category'),
        document.getElementById('edit-task-category')
    ];

    selects.forEach(select => {
        select.innerHTML = '<option value="">Выберите категорию</option>';
        currentCategories.forEach(category => {
            const option = document.createElement('option');
            option.value = category.id;
            option.textContent = truncateText(category.title, 25);
            select.appendChild(option);
        });
    });
}

// Добавление задачи
async function addTask() {
    const nameInput = document.getElementById('task-name');
    const name = nameInput.value.trim();
    const categoryId = document.getElementById('task-category').value;

    if (!name) {
        alert('Введите название задачи');
        return;
    }

    try {
        const response = await fetch('/api/TodoItems', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${authToken}`
            },
            body: JSON.stringify({
                name: name,
                categoryId: categoryId || null,
                isComplete: false
            })
        });

        if (!response.ok) throw new Error('Ошибка создания задачи');

        nameInput.value = '';
        document.getElementById('task-category').value = '';
        await loadTasks();
    } catch (error) {
        console.error('Ошибка:', error);
        alert('Не удалось создать задачу: ' + error.message);
    }
}

// Изменение статуса задачи
async function toggleTaskStatus(taskId, isComplete) {
    try {
        const task = currentTasks.find(t => t.id === taskId);
        if (!task) return;

        const response = await fetch(`/api/TodoItems/${taskId}`, {
            method: 'PUT',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${authToken}`
            },
            body: JSON.stringify({
                ...task,
                isComplete: isComplete
            })
        });

        if (!response.ok) throw new Error('Ошибка обновления задачи');

        await loadTasks();
    } catch (error) {
        console.error('Ошибка:', error);
    }
}

// Удаление задачи
async function deleteTask(taskId) {
    try {
        const response = await fetch(`/api/TodoItems/${taskId}`, {
            method: 'DELETE',
            headers: {
                'Authorization': `Bearer ${authToken}`
            }
        });

        if (!response.ok) throw new Error('Ошибка удаления задачи');

        await loadTasks();
    } catch (error) {
        console.error('Ошибка:', error);
        alert('Не удалось удалить задачу: ' + error.message);
    }
}

// Подтверждение удаления задачи
function confirmDeleteTask(taskId) {
    if (confirm('Вы уверены, что хотите удалить эту задачу?')) {
        deleteTask(taskId);
    }
}

// Редактирование задачи
function openEditTaskModal(taskId) {
    const task = currentTasks.find(t => t.id === taskId);
    if (!task) return;

    editingTaskId = taskId;
    document.getElementById('edit-task-name').value = task.name;
    document.getElementById('edit-task-completed').checked = task.isComplete;
    document.getElementById('edit-task-category').value = task.categoryId || '';
    document.getElementById('edit-modal').style.display = 'flex';
}

// Обновление задачи
async function saveTask() {
    const name = document.getElementById('edit-task-name').value.trim();
    const isComplete = document.getElementById('edit-task-completed').checked;
    const categoryId = document.getElementById('edit-task-category').value;

    if (!name) {
        alert('Введите название задачи');
        return;
    }

    try {
        const response = await fetch(`/api/TodoItems/${editingTaskId}`, {
            method: 'PUT',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${authToken}`
            },
            body: JSON.stringify({
                id: editingTaskId,
                name: name,
                isComplete: isComplete,
                categoryId: categoryId
            })
        });

        if (!response.ok) throw new Error('Ошибка обновления задачи');

        document.getElementById('edit-modal').style.display = 'none';
        await loadTasks();
    } catch (error) {
        console.error('Ошибка:', error);
        alert('Не удалось обновить задачу: ' + error.message);
    }
}

// Управление категориями
function startEditCategory(categoryId) {
    const category = currentCategories.find(c => c.id === categoryId);
    if (!category) return;

    console.log("Editing category:", category);
    document.getElementById('edit-category-name').value = category.title;
    document.getElementById('update-category').onclick = function () {
        updateCategory(categoryId);
    };
    document.getElementById('edit-category-modal').style.display = 'flex';
}

async function updateCategory(categoryId) {
    const input = document.getElementById('edit-category-name');
    const newTitle = input.value.trim();

    if (!newTitle) {
        alert('Введите название категории');
        return;
    }

    try {
        // 1. Отправляем запрос на сервер
        const response = await fetch(`/api/Categories/${categoryId}`, {
            method: 'PUT',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${authToken}`
            },
            body: JSON.stringify({
                id: categoryId,
                title: newTitle
            })
        });

        if (!response.ok) {
            const errorData = await response.json().catch(() => null);
            throw new Error(errorData?.Message || errorData?.message || 'Ошибка обновления категории');
        }

        // 2. Обновляем локальные данные
        const updatedCategory = currentCategories.find(c => c.id === categoryId);
        if (updatedCategory) {
            updatedCategory.title = newTitle;
        }

        // 3. Обновляем задачи, где использовалась эта категория
        currentTasks.forEach(task => {
            if (task.categoryId === categoryId) {
                task.categoryTitle = newTitle; // Обновляем название категории в задачах
            }
        });

        // 4. Обновляем UI
        renderCategories();
        renderTasks();
        populateCategoryDropdowns();

        // 5. Закрываем модальное окно
        document.getElementById('edit-category-modal').style.display = 'none';

    } catch (error) {
        console.error('Category update error:', error);
        alert(error.message || 'Не удалось обновить категорию');
    }
}

async function addCategory() {
    const input = document.getElementById('category-name');
    const title = input.value.trim();

    if (!title) {
        alert('Введите название категории');
        return;
    }

    try {
        console.log("Sending category data:", { title: title });

        const response = await fetch('/api/Categories', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${authToken}`
            },
            body: JSON.stringify({
                title: title
            })
        });

        console.log("Response status:", response.status);

        if (!response.ok) {
            const errorData = await response.json().catch(() => null);
            console.error("Error details:", errorData);
            throw new Error(errorData?.message || errorData?.Message || 'Ошибка создания категории');
        }

        const result = await response.json();
        console.log("Category created:", result);

        document.getElementById('category-form').style.display = 'none';
        input.value = '';
        await loadCategories();
    } catch (error) {
        console.error('Category creation error:', error);
        alert(error.message || 'Ошибка создания категории. Проверьте консоль для деталей.');
    }
}

// Удаление категории
async function deleteCategory(categoryId) {
    try {
        const response = await fetch(`/api/Categories/${categoryId}`, {
            method: 'DELETE',
            headers: {
                'Authorization': `Bearer ${authToken}`
            }
        });

        if (!response.ok) throw new Error('Ошибка удаления категории');

        // Обновляем данные локально
        currentCategories = currentCategories.filter(c => c.id !== categoryId);
        currentTasks = currentTasks.filter(t => t.categoryId !== categoryId);

        renderCategories();
        renderTasks();
        populateCategoryDropdowns();
        updateStats();
    } catch (error) {
        console.error('Ошибка:', error);
        alert('Не удалось удалить категорию: ' + error.message);
    }
}

function confirmDeleteCategory(categoryId) {
    if (confirm('Вы уверены, что хотите удалить эту категорию? Все связанные задачи также будут удалены.')) {
        deleteCategory(categoryId);
    }
}

// Обновление статистики
function updateStats() {
    document.getElementById('total-tasks').textContent = `${currentTasks.length} задач`;
    const completedCount = currentTasks.filter(t => t.isComplete).length;
    document.getElementById('completed-tasks').textContent = `${completedCount} выполнено`;
}

// Обновление активной кнопки фильтра
function updateActiveFilterButton() {
    const buttons = document.querySelectorAll('.filter-btn');
    buttons.forEach(btn => {
        if (btn.dataset.filter === currentFilter) {
            btn.classList.add('active');
        } else {
            btn.classList.remove('active');
        }
    });
}

// Инициализация обработчиков событий
function initEventListeners() {

    // Добавление задачи
    document.getElementById('add-task')?.addEventListener('click', addTask);
    document.getElementById('task-name')?.addEventListener('keypress', function (e) {
        if (e.key === 'Enter') addTask();
    });

    // Управление категориями
    document.getElementById('new-category-btn')?.addEventListener('click', function () {
        document.getElementById('category-form').style.display = 'block';
        document.getElementById('category-name').value = '';
    });

    const saveCategoryBtn = document.getElementById('save-category-btn');
    const cancelCategoryBtn = document.getElementById('cancel-category');

    if (saveCategoryBtn) {
        saveCategoryBtn.onclick = null;
        saveCategoryBtn.addEventListener('click', addCategory);
    }

    if (cancelCategoryBtn) {
        cancelCategoryBtn.onclick = null;
        cancelCategoryBtn.addEventListener('click', function () {
            document.getElementById('category-form').style.display = 'none';
        });
    }

    // Модальное окно редактирования задачи
    document.getElementById('save-task')?.addEventListener('click', saveTask);
    document.getElementById('cancel-edit')?.addEventListener('click', function () {
        document.getElementById('edit-modal').style.display = 'none';
    });
    document.querySelector('.close-modal')?.addEventListener('click', function () {
        document.getElementById('edit-modal').style.display = 'none';
    });

    // Модальное окно редактирования категории
    document.getElementById('cancel-category-edit')?.addEventListener('click', function () {
        document.getElementById('edit-category-modal').style.display = 'none';
    });
    document.querySelector('.close-category-modal')?.addEventListener('click', function () {
        document.getElementById('edit-category-modal').style.display = 'none';
    });

    // Фильтрация задач
    document.querySelectorAll('.filter-btn').forEach(btn => {
        btn.addEventListener('click', function () {
            currentFilter = this.dataset.filter;
            loadTasks();
        });
    });

    // Аутентификация - только если элементы существуют
    const loginBtn = document.getElementById('login-btn');
    const registerBtn = document.getElementById('register-btn');
    const logoutBtn = document.getElementById('logout-btn');

    if (loginBtn) loginBtn.addEventListener('click', login);
    if (registerBtn) registerBtn.addEventListener('click', register);
    if (logoutBtn) logoutBtn.addEventListener('click', logout);

    // Управление вкладками авторизации
    document.querySelectorAll('.auth-tab').forEach(tab => {
        tab.addEventListener('click', function () {
            document.querySelectorAll('.auth-tab').forEach(t => t.classList.remove('active'));
            this.classList.add('active');

            document.getElementById('login-form').style.display =
                this.dataset.tab === 'login' ? 'block' : 'none';
            document.getElementById('register-form').style.display =
                this.dataset.tab === 'register' ? 'block' : 'none';
        });
    });

    // Закрытие модальных окон при клике вне области
    window.addEventListener('click', function (event) {
        if (event.target === document.getElementById('edit-modal')) {
            document.getElementById('edit-modal').style.display = 'none';
        }
        if (event.target === document.getElementById('edit-category-modal')) {
            document.getElementById('edit-category-modal').style.display = 'none';
        }
    });
}

// Глобальные функции
window.toggleTaskStatus = toggleTaskStatus;
window.openEditTaskModal = openEditTaskModal;
window.confirmDeleteTask = confirmDeleteTask;
window.startEditCategory = startEditCategory;
window.confirmDeleteCategory = confirmDeleteCategory;
window.addCategory = addCategory;