import { createStore } from 'vuex';

const store = createStore({
    // 定義你的 Vuex 配置
    state: {
        Auth: null,
        Role:0
    },
    mutations: {
        SET_AUTH(state, payload) {
            state.Auth = payload
        },
        SET_ROLE(state, payload) {
            state.Role = payload
        }
    }
});

export default store;