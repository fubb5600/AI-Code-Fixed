import { createStore } from 'vuex';

const store = createStore({
    // 定義你的 Vuex 配置
    state: {
        Auth: null,
        Role: 0,
        UserInfo: null,
        PersonalData: null,
        UserData: null
    },
    getters: {
        getUserGroup(state) {
            console.log('getter');
            console.log(state.Role);
            return state.Role;
        },
        getAuthList(state) {
            console.log('getter2');
            console.log(state.Auth);
            return state.Auth;
        },
    },
    mutations: {
        SETUSERGROUP(state, data) {
            state.Role = data
        },
        SET_AUTH(state, payload) {
            state.Auth = payload
        },
        SET_ROLE(state, payload) {
            state.Role = payload
        },
        SET_USERINFO(state, payload) {
            state.UserInfo = payload
        },
        SET_PERSONALDTA(state, payload) {
            state.PersonalData = payload
        },
        SET_USERDTA(state, payload) {
            state.UserData = payload
        },
    }
});

export default store;