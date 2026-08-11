<template>
    <Modal ref="loginModal" :title="getTitle" @closed="onModalClosed">
        <template v-slot:modal-body>
            <div class="row g-3">
                <div class="col-md-6">
                    <label for="username" class="form-label">
                        {{ $t('login.username') }}
                    </label>
                    <input v-model="username" type="text" class="form-control" id="username" required>
                </div>
                <div class="col-md-6">
                    <label for="password" class="form-label">
                        {{ $t('login.password') }}
                    </label>
                    <input v-model="password" type="password" class="form-control" id="password" required>
                </div>
                <div v-if="error" class="col-12">
                    <div class="alert alert-danger" role="alert">
                        {{ error }}
                    </div>
                </div>
            </div>
        </template>
        <template v-slot:footer>
            <button type="button" class="btn btn-primary" @click="login" :disabled="isLoading">
                <span v-if="isLoading" class="spinner-border spinner-border-sm me-2" role="status"></span>
                {{ $t('login.submit') }}
            </button>
        </template>
    </Modal>
</template>

<script lang="ts">
    import { defineComponent, defineAsyncComponent } from 'vue';
    import { mapActions } from 'vuex';

    const Modal = defineAsyncComponent(() =>
        import('./ModalComponent.vue')
    );

    export default defineComponent({
        name: 'LoginModalComponent',
        components: {
            Modal
        },
        data() {
            return {
                lang: this.$t,
                username: "",
                password: "",
                error: "",
                isLoading: false
            }
        },
        computed: {
            getTitle(): string {
                return this.lang('nav-menu.login');
            }
        },
        methods: {
            ...mapActions('auth', {
                auth: 'login'
            }),
            onModalClosed() {
                // Сбрасываем форму при закрытии модалки
                this.username = "";
                this.password = "";
                this.error = "";
                this.isLoading = false;
            },
            async login() {
                this.error = "";

                if (!this.username.trim() || !this.password.trim()) {
                    this.error = this.lang('login.emptyFields');
                    return;
                }

                this.isLoading = true;

                try {
                    const response = await this.auth({
                        username: this.username,
                        password: this.password
                    });

                    if (response.error) {
                        this.error = response.error;
                        this.isLoading = false;
                        return;
                    }

                    // ✅ Закрываем модалку через ref перед редиректом
                    const modalRef = this.$refs.loginModal as any;
                    if (modalRef && typeof modalRef.close === 'function') {
                        modalRef.close();
                        // Ждём закрытия модалки
                        await new Promise(resolve => setTimeout(resolve, 300));
                    }

                    // Редирект после успешного логина
                    const redirect = this.$route.query.redirect as string | undefined;
                    if (redirect) {
                        this.$router.push(decodeURIComponent(redirect));
                    } else {
                        this.$router.push('/');
                    }
                } catch (err: any) {
                    console.error('Login error:', err);
                    this.error = this.lang('login.failed');
                } finally {
                    this.isLoading = false;
                }
            }
        }
    });
</script>

<style>
</style>