import { createAxios } from "../../lib/factory";
import { type AxiosInstance } from "axios";
import type { User } from '@/types/user';

export interface UserState {
    user: User | null;
}

export default {
    namespaced: true,
    state: {
        user: null
    } as UserState,

    mutations: {
        setUser(state: UserState, user: User) {
            state.user = user;
        }
    },

    actions: {
        async getUser(context: any, id: number) {
            const axios: AxiosInstance = createAxios();

            const result = await axios.get<User>(`/api/user?id=${id}`).catch((err: any) => {
                throw err;
            });
            return result;
        },

        async isAdmin(context: any) {
            const axios: AxiosInstance = createAxios();

            const result = await axios.get<boolean>(`/api/user/isadmin`).catch((err: any) => {
                throw err;
            });
            return result.data;
        }
    }
};