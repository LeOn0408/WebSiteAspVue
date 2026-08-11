<template>
    <div class="admin-page">
        <!-- Заголовок -->
        <div class="admin-header">
            <h1 class="admin-title">
                <i class="bi bi-speedometer2 me-2"></i>
                {{ $t('admin-panel.title') || 'Панель управления' }}
            </h1>
            <p class="admin-subtitle">
                {{ $t('admin-panel.subtitle') || 'Управление контентом и пользователями' }}
            </p>
        </div>

        <!-- Статистика (заглушка) -->
        <div class="stats-grid">
            <div class="stat-card" v-for="stat in stats" :key="stat.label">
                <div class="stat-icon" :style="{ background: stat.gradient }">
                    <i :class="stat.icon"></i>
                </div>
                <div class="stat-info">
                    <div class="stat-value">{{ stat.value }}</div>
                    <div class="stat-label">{{ $t(stat.labelKey) || stat.label }}</div>
                </div>
            </div>
        </div>

        <!-- Быстрые действия -->
        <div class="quick-actions">
            <h2 class="section-title">
                <i class="bi bi-lightning-charge me-2"></i>
                {{ $t('admin-panel.quickActions') || 'Быстрые действия' }}
            </h2>
            <div class="actions-grid">
                <button v-for="action in actions"
                        :key="action.label"
                        class="action-card"
                        @click="handleAction(action.id)">
                    <div class="action-icon" :style="{ background: action.gradient }">
                        <i :class="action.icon"></i>
                    </div>
                    <div class="action-label">{{ $t(action.labelKey) || action.label }}</div>
                    <div class="action-desc">{{ $t(action.descKey) || action.desc }}</div>
                </button>
            </div>
        </div>

        <!-- Последние посты (заглушка) -->
        <div class="recent-posts">
            <h2 class="section-title">
                <i class="bi bi-journal-text me-2"></i>
                {{ $t('admin-panel.recentPosts') || 'Последние посты' }}
            </h2>
            <div class="posts-placeholder">
                <div class="placeholder-item" v-for="i in 3" :key="i">
                    <div class="placeholder-avatar"></div>
                    <div class="placeholder-content">
                        <div class="placeholder-line w-75"></div>
                        <div class="placeholder-line w-50"></div>
                    </div>
                    <div class="placeholder-badge"></div>
                </div>
            </div>
        </div>
    </div>
</template>

<script lang="ts">
    import { defineComponent } from 'vue';
    import { useRouter } from 'vue-router';

    export default defineComponent({
        name: 'AdminPage',
        setup() {
            const router = useRouter();

            const stats = [
                { icon: 'bi bi-journal-text', value: '12', label: 'Постов', labelKey: 'admin-panel.stats.posts', gradient: 'linear-gradient(135deg, #667eea, #764ba2)' },
                { icon: 'bi bi-eye', value: '1,234', label: 'Просмотров', labelKey: 'admin-panel.stats.views', gradient: 'linear-gradient(135deg, #f093fb, #f5576c)' },
                { icon: 'bi bi-chat-dots', value: '56', label: 'Комментариев', labelKey: 'admin-panel.stats.comments', gradient: 'linear-gradient(135deg, #4facfe, #00f2fe)' },
                { icon: 'bi bi-people', value: '89', label: 'Пользователей', labelKey: 'admin-panel.stats.users', gradient: 'linear-gradient(135deg, #43e97b, #38f9d7)' },
            ];

            const actions = [
                { id: 'new-post', icon: 'bi bi-plus-circle', label: 'Новый пост', labelKey: 'admin-panel.actions.newPost', desc: 'Создать новую статью', descKey: 'admin-panel.actions.newPostDesc', gradient: 'linear-gradient(135deg, #667eea, #764ba2)' },
                { id: 'manage-posts', icon: 'bi bi-journals', label: 'Управление постами', labelKey: 'admin-panel.actions.managePosts', desc: 'Редактировать и удалять', descKey: 'admin-panel.actions.managePostsDesc', gradient: 'linear-gradient(135deg, #f093fb, #f5576c)' },
                { id: 'media', icon: 'bi bi-images', label: 'Медиафайлы', labelKey: 'admin-panel.actions.media', desc: 'Загрузка изображений', descKey: 'admin-panel.actions.mediaDesc', gradient: 'linear-gradient(135deg, #4facfe, #00f2fe)' },
                { id: 'settings', icon: 'bi bi-gear', label: 'Настройки', labelKey: 'admin-panel.actions.settings', desc: 'Конфигурация блога', descKey: 'admin-panel.actions.settingsDesc', gradient: 'linear-gradient(135deg, #43e97b, #38f9d7)' },
            ];

            const handleAction = (actionId: string) => {
                // TODO: Реализовать переходы на страницы действий
                console.log('Action clicked:', actionId);

                switch (actionId) {
                    case 'new-post':
                        // router.push('/admin/new-post');
                        alert('Скоро: Создание нового поста');
                        break;
                    case 'manage-posts':
                        // router.push('/admin/posts');
                        alert('Скоро: Управление постами');
                        break;
                    case 'media':
                        // router.push('/admin/media');
                        alert('Скоро: Медиафайлы');
                        break;
                    case 'settings':
                        // router.push('/admin/settings');
                        alert('Скоро: Настройки');
                        break;
                }
            };

            return { stats, actions, handleAction };
        }
    });
</script>

<style scoped>
    .admin-page {
        padding: 2rem;
        min-height: 100%;
    }

    /* Заголовок */
    .admin-header {
        margin-bottom: 2rem;
        padding-bottom: 1.5rem;
        border-bottom: 2px solid rgba(102, 126, 234, 0.1);
    }

    .admin-title {
        font-size: 2rem;
        font-weight: 800;
        color: #2c3e50;
        margin-bottom: 0.5rem;
        display: flex;
        align-items: center;
    }

        .admin-title i {
            color: #667eea;
        }

    .admin-subtitle {
        color: #7f8c8d;
        font-size: 1rem;
        margin: 0;
    }

    /* Статистика */
    .stats-grid {
        display: grid;
        grid-template-columns: repeat(auto-fit, minmax(240px, 1fr));
        gap: 1.5rem;
        margin-bottom: 2.5rem;
    }

    .stat-card {
        background: white;
        border-radius: 16px;
        padding: 1.5rem;
        display: flex;
        align-items: center;
        gap: 1rem;
        box-shadow: 0 4px 20px rgba(0, 0, 0, 0.06);
        transition: all 0.3s ease;
        border: 1px solid rgba(0, 0, 0, 0.04);
    }

        .stat-card:hover {
            transform: translateY(-4px);
            box-shadow: 0 8px 30px rgba(0, 0, 0, 0.12);
        }

    .stat-icon {
        width: 56px;
        height: 56px;
        border-radius: 14px;
        display: flex;
        align-items: center;
        justify-content: center;
        font-size: 1.5rem;
        color: white;
        flex-shrink: 0;
    }

    .stat-value {
        font-size: 1.75rem;
        font-weight: 800;
        color: #2c3e50;
        line-height: 1.2;
    }

    .stat-label {
        font-size: 0.85rem;
        color: #7f8c8d;
        font-weight: 500;
    }

    /* Секции */
    .section-title {
        font-size: 1.25rem;
        font-weight: 700;
        color: #2c3e50;
        margin-bottom: 1.25rem;
        display: flex;
        align-items: center;
    }

        .section-title i {
            color: #667eea;
        }

    /* Быстрые действия */
    .quick-actions {
        margin-bottom: 2.5rem;
    }

    .actions-grid {
        display: grid;
        grid-template-columns: repeat(auto-fit, minmax(220px, 1fr));
        gap: 1rem;
    }

    .action-card {
        background: white;
        border: 2px solid transparent;
        border-radius: 14px;
        padding: 1.25rem;
        cursor: pointer;
        transition: all 0.3s ease;
        text-align: left;
        box-shadow: 0 2px 10px rgba(0, 0, 0, 0.04);
    }

        .action-card:hover {
            border-color: #667eea;
            transform: translateY(-3px);
            box-shadow: 0 8px 25px rgba(102, 126, 234, 0.15);
        }

    .action-icon {
        width: 44px;
        height: 44px;
        border-radius: 10px;
        display: flex;
        align-items: center;
        justify-content: center;
        font-size: 1.25rem;
        color: white;
        margin-bottom: 0.75rem;
    }

    .action-label {
        font-weight: 600;
        color: #2c3e50;
        margin-bottom: 0.25rem;
        font-size: 0.95rem;
    }

    .action-desc {
        font-size: 0.8rem;
        color: #95a5a6;
    }

    /* Последние посты (placeholder) */
    .recent-posts {
        background: white;
        border-radius: 16px;
        padding: 1.5rem;
        box-shadow: 0 4px 20px rgba(0, 0, 0, 0.06);
    }

    .posts-placeholder {
        display: flex;
        flex-direction: column;
        gap: 1rem;
    }

    .placeholder-item {
        display: flex;
        align-items: center;
        gap: 1rem;
        padding: 1rem;
        border-radius: 10px;
        background: #f8f9fa;
    }

    .placeholder-avatar {
        width: 48px;
        height: 48px;
        border-radius: 10px;
        background: linear-gradient(135deg, #e0e0e0, #f5f5f5);
        animation: shimmer 1.5s infinite;
    }

    .placeholder-content {
        flex: 1;
        display: flex;
        flex-direction: column;
        gap: 0.5rem;
    }

    .placeholder-line {
        height: 12px;
        border-radius: 6px;
        background: linear-gradient(90deg, #e0e0e0, #f5f5f5, #e0e0e0);
        background-size: 200% 100%;
        animation: shimmer 1.5s infinite;
    }

        .placeholder-line.w-75 {
            width: 75%;
        }

        .placeholder-line.w-50 {
            width: 50%;
        }

    .placeholder-badge {
        width: 60px;
        height: 24px;
        border-radius: 12px;
        background: linear-gradient(90deg, #e0e0e0, #f5f5f5, #e0e0e0);
        background-size: 200% 100%;
        animation: shimmer 1.5s infinite;
    }

    @keyframes shimmer {
        0% {
            background-position: -200% 0;
        }

        100% {
            background-position: 200% 0;
        }
    }

    /* Адаптивность */
    @media (max-width: 768px) {
        .admin-page {
            padding: 1.25rem;
        }

        .admin-title {
            font-size: 1.5rem;
        }

        .stats-grid {
            grid-template-columns: repeat(2, 1fr);
            gap: 1rem;
        }

        .stat-card {
            padding: 1rem;
        }

        .stat-icon {
            width: 44px;
            height: 44px;
            font-size: 1.25rem;
        }

        .stat-value {
            font-size: 1.4rem;
        }

        .actions-grid {
            grid-template-columns: 1fr;
        }
    }

    @media (max-width: 480px) {
        .stats-grid {
            grid-template-columns: 1fr;
        }

        .admin-header {
            margin-bottom: 1.5rem;
            padding-bottom: 1rem;
        }
    }
</style>