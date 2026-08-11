import { Helper } from '@/lib/helper';
import { type AxiosInstance } from "axios";
import { createAxios } from "../../lib/factory";
import type { User, AuthResponse } from '@/types/user';

export interface AuthState {
    isLoggedIn: boolean;
    user: User | null;
    isInitialized: boolean; 
}

export default {
    namespaced: true,
    state: {
        isLoggedIn: false,
        user: null,
        isInitialized: false
    } as AuthState,

    mutations: {
        login(state: AuthState, user: User) {
            state.isLoggedIn = true;
            state.user = user;
        },
        logout(state: AuthState) {
            state.isLoggedIn = false;
            state.user = null;
        },
        setInitialized(state: AuthState) { 
            state.isInitialized = true;
        }
    },

    actions: {
        async init(context: any) {
            if (context.state.isInitialized) {
                return context.state.isLoggedIn;
            }

            const axios: AxiosInstance = createAxios();

            try {
                await axios.get('/api/validate');
                const userResponse = await axios.get('/api/user/me');
                const user: User = userResponse.data;

                context.commit('login', user);
                return true;
            } catch (error: any) {
                context.commit('logout');
                return false;
            } finally {
                context.commit('setInitialized');
            }
        },

        async login(context: any, credentials: { username: string, password: string }) {
            const hashPass: string = await Helper.sha256(credentials.password);
            const axios: AxiosInstance = createAxios();

            try {
                const result = await axios.post<AuthResponse>("/api/authenticate", {
                    hashPass,
                    username: credentials.username
                });

                if (result.data.user) {
                    context.commit('login', result.data.user);
                    context.commit('setInitialized');
                }

                return result;
            } catch (error: any) {
                context.commit('logout');
                context.commit('setInitialized');
                return { error: error.response?.data?.title || error.message };
            }
        },

        async logout(context: any) {
            const axios: AxiosInstance = createAxios();

            try {
                await axios.post('/api/logout');
            } catch (error) {
                console.error('Logout error:', error);
            }

            context.commit('logout');
            context.commit('setInitialized');
        }
    }
};