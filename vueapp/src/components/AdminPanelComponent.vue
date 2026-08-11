<template>
    <div v-if="isLoggedIn" class="admin-panel-bar">
        <div class="admin-panel-container d-flex justify-content-between align-items-center">
            <div class="user-info d-flex align-items-center gap-3">
                <div class="user-avatar">{{ userInitials }}</div>
                <div class="user-details">
                    <div class="user-name">
                        👋 {{ $t('admin-panel.welcome') }}, <strong>{{ user.firstName }}</strong>!
                    </div>
                    <div class="user-meta">
                        <span class="user-email">{{ user.email }}</span>
                        <span class="badge" :class="isAdminBadgeClass">{{ userRole }}</span>
                    </div>
                </div>
            </div>

            <div class="admin-actions d-flex align-items-center gap-2">
                <router-link to="/admin" class="btn btn-action">
                    <i class="bi bi-speedometer2 me-1"></i>
                    {{ $t('admin-panel.dashboard') || 'Панель' }}
                </router-link>

                <button class="btn btn-action" @click="$emit('addNew')">
                    <i class="bi bi-plus-circle me-1"></i>
                    {{ $t('admin-panel.addnew') }}
                </button>

                <!-- ✅ Возвращаем data-bs-toggle для автоматической инициализации -->
                <div class="dropdown">
                    <button class="btn btn-action dropdown-toggle"
                            type="button"
                            data-bs-toggle="dropdown"
                            aria-expanded="false">
                        <i class="bi bi-person-circle me-1"></i>
                        {{ user.userName }}
                    </button>
                    <ul class="dropdown-menu dropdown-menu-end">
                        <li>
                            <router-link to="/admin" class="dropdown-item">
                                <i class="bi bi-speedometer2"></i>
                                {{ $t('admin-panel.dashboard') || 'Панель управления' }}
                            </router-link>
                        </li>
                        <li><hr class="dropdown-divider"></li>
                        <li>
                            <button class="dropdown-item" @click="handleLogout">
                                <i class="bi bi-box-arrow-right"></i>
                                {{ $t('admin-panel.logout') }}
                            </button>
                        </li>
                    </ul>
                </div>
            </div>
        </div>
    </div>
</template>

<script lang="ts">
    import { defineComponent } from 'vue';
    import { mapState, mapActions } from 'vuex';
    import type { User } from '@/types/user';

    export default defineComponent({
        name: 'AdminPanelComponent',
        emits: ['addNew'],

        // ✅ Автозакрытие dropdown при навигации
        watch: {
            '$route'() {
                this.closeAllDropdowns();
            }
        },

        beforeUnmount() {
            this.closeAllDropdowns();
        },

        computed: {
            ...mapState('auth', ['isLoggedIn', 'user']),

            userInitials(): string {
                const user = this.user as User;
                if (!user) return '?';
                const first = user.firstName?.charAt(0)?.toUpperCase() || '';
                const last = user.lastName?.charAt(0)?.toUpperCase() || '';
                return first + last || user.userName?.charAt(0)?.toUpperCase() || '?';
            },

            userRole(): string {
                const user = this.user as User;
                return user?.isAdmin ? 'Admin' : 'User';
            },

            isAdminBadgeClass(): string {
                const user = this.user as User;
                return user?.isAdmin ? 'bg-danger' : 'bg-secondary';
            }
        },

        methods: {
            ...mapActions('auth', ['logout']),

            // ✅ Простая очистка всех dropdown
            closeAllDropdowns() {
                try {
                    document.querySelectorAll('.dropdown-menu.show').forEach(el => {
                        el.classList.remove('show');
                        el.removeAttribute('style');
                    });

                    // @ts-ignore
                    const bootstrap = (window as any).bootstrap;
                    if (bootstrap && bootstrap.Dropdown) {
                        document.querySelectorAll('[data-bs-toggle="dropdown"]').forEach(el => {
                            const instance = bootstrap.Dropdown.getInstance(el);
                            if (instance) {
                                try { instance.hide(); } catch (e) { }
                            }
                        });
                    }
                } catch (err) {
                    console.warn('Dropdown cleanup error:', err);
                }
            },

            async handleLogout() {
                this.closeAllDropdowns();

                if (confirm(this.$t('admin-panel.confirmLogout') || 'Вы уверены, что хотите выйти?')) {
                    await this.logout();
                    this.$router.push('/');
                }
            }
        }
    });
</script>

<style scoped>
    .admin-panel-bar {
        background: linear-gradient(135deg, #1a2a3a 0%, #2c3e50 50%, #34495e 100%);
        color: #ffffff;
        padding: 0.75rem 1.5rem;
        border-bottom: 1px solid rgba(255, 255, 255, 0.1);
        box-shadow: 0 2px 10px rgba(0, 0, 0, 0.15);
        position: relative;
        z-index: 1001;
    }

    .admin-panel-container {
        max-width: 1200px;
        margin: 0 auto;
        width: 100%;
    }

    .user-avatar {
        width: 40px;
        height: 40px;
        border-radius: 50%;
        background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
        display: flex;
        align-items: center;
        justify-content: center;
        font-weight: 700;
        font-size: 0.9rem;
        color: white;
        border: 2px solid rgba(255, 255, 255, 0.2);
        flex-shrink: 0;
    }

    .user-details {
        display: flex;
        flex-direction: column;
        gap: 0.15rem;
    }

    .user-name {
        font-size: 0.95rem;
        font-weight: 500;
        line-height: 1.2;
    }

    .user-meta {
        display: flex;
        align-items: center;
        gap: 0.5rem;
        font-size: 0.75rem;
        opacity: 0.8;
    }

    .user-email {
        color: #a8c5d6;
    }

    .badge {
        font-size: 0.65rem;
        padding: 0.15rem 0.5rem;
        font-weight: 600;
    }

    .btn-action {
        background: rgba(255, 255, 255, 0.1);
        border: 1px solid rgba(255, 255, 255, 0.2);
        color: #ffffff;
        font-size: 0.85rem;
        padding: 0.4rem 1rem;
        border-radius: 6px;
        transition: all 0.2s ease;
        white-space: nowrap;
    }

        .btn-action:hover {
            background: rgba(255, 255, 255, 0.2);
            border-color: rgba(255, 255, 255, 0.4);
            color: #ffffff;
            transform: translateY(-1px);
        }

        .btn-action:active {
            transform: translateY(0);
        }

    /* router-link как кнопка */
    .admin-panel-bar a.btn-action {
        text-decoration: none;
        display: inline-flex;
        align-items: center;
    }

    /* ✅ Dropdown стили */
    .admin-panel-bar :deep(.dropdown-menu) {
        background: #2c3e50 !important;
        border: 1px solid rgba(255, 255, 255, 0.15);
        box-shadow: 0 8px 30px rgba(0, 0, 0, 0.4);
        border-radius: 8px;
        padding: 0.5rem 0;
        margin-top: 0.5rem;
        z-index: 1050 !important;
    }

    .admin-panel-bar :deep(.dropdown-item) {
        color: #ffffff !important;
        padding: 0.5rem 1.25rem;
        font-size: 0.85rem;
        transition: background 0.2s ease;
        display: flex;
        align-items: center;
        gap: 0.5rem;
        cursor: pointer;
        background: transparent;
        border: none;
        width: 100%;
        text-align: left;
        text-decoration: none;
    }

    .admin-panel-bar :deep(.dropdown-item:hover) {
        background: rgba(255, 255, 255, 0.15);
        color: #ffffff;
    }

    .admin-panel-bar :deep(.dropdown-divider) {
        border-color: rgba(255, 255, 255, 0.1);
        margin: 0.25rem 0;
    }

    /* Адаптивность */
    @media (max-width: 768px) {
        .admin-panel-bar {
            padding: 0.6rem 1rem;
        }

        .user-meta {
            display: none;
        }

        .btn-action {
            padding: 0.35rem 0.75rem;
            font-size: 0.8rem;
        }

        .user-avatar {
            width: 32px;
            height: 32px;
            font-size: 0.75rem;
        }
    }

    @media (max-width: 480px) {
        .admin-panel-container {
            flex-direction: column;
            align-items: flex-start !important;
            gap: 0.75rem;
        }

        .admin-actions {
            width: 100%;
            justify-content: flex-end;
        }

        .user-name {
            font-size: 0.85rem;
        }
    }
</style>