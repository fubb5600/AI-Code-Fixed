<template>
    <v-dialog v-model="dialogVisible" max-width="600" persistent>
        <v-card>
            <v-card-title class="d-flex align-center ma-2">
                <v-icon class="mr-2" icon="mdi-checkbox-marked-outline" color="secondary"></v-icon>
                <span class="text-h8 font-weight-bold text-secondary" align-center>{{ formTitle }}</span>
                <v-spacer></v-spacer>
                <v-btn icon="mdi-close" @click="closeDialog" variant="plain"></v-btn>
            </v-card-title>
            <v-divider></v-divider>
            <v-card-text>
                <UserForm  @result="userInfoResult" @close="closeDialog" />
            </v-card-text>
        </v-card>
    </v-dialog>
</template>


<script setup lang="ts">
    import { ref, watch } from 'vue';
    import { type UserInfo, type UserInfoViewModel } from '@/types/apiInterface';
    import { type UserInfoFormConfig } from '@/types/vueInterface';
    import { useStore } from 'vuex';

    import UserForm from '@/components/UserForm.vue';
  

    const props = defineProps({
        modelValue: {
            type: Boolean,
            required: true,
        },
        add: {
            type: Object as () => UserInfo | null,
            default: null,
        },
        edit: {
            type: Object as () => UserInfoViewModel | null,
            default: null,
        },
    });

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
        'result': [val: Boolean],
    }>();

    const store = useStore();
    const formTitle = ref('');
    const dialogVisible = ref(false);
    const userAddData = ref<UserInfo | null>();
    const userEditData = ref<UserInfoViewModel | null>();

    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
    });

    watch(() => props.add, (newVal) => {
        if (newVal) {
            formTitle.value = "新增使用者";
            userAddData.value = newVal;
            store.commit('SET_USERDTA', userAddData.value);
        }
    });

    watch(() => props.edit, (newVal) => {
        if (newVal) {
            formTitle.value = "編輯使用者";
            userEditData.value = newVal;
            store.commit('SET_USERDTA', userEditData.value);
        }
    });

    const userInfoResult = (isSuccess: boolean) => {
        if (isSuccess) {
            confirmResult(true);
        }
        else {
            confirmResult(false);
        }
    };

    const closeDialog = () => {
        emit('update:modelValue', !dialogVisible.value);
    };

    const confirmResult = (bool: boolean) => {
        emit('result', bool);
        closeDialog();
    };
</script>
