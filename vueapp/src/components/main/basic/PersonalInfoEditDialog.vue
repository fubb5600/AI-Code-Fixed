<template>
    <v-dialog v-model="dialogVisible" max-width="1100px" persistent>
        <v-card>
            <v-card-title class="d-flex align-center ma-2">
                <v-icon class="mr-2" icon="mdi-checkbox-marked-outline" color="secondary"></v-icon>
                <span class="text-h8 font-weight-bold text-secondary" align-center>{{ formTitle }}</span>
                <v-spacer></v-spacer>
                <v-btn icon="mdi-close" @click="closeDialog" variant="plain"></v-btn>
            </v-card-title>
            <v-divider></v-divider>
            <v-card-text>
                <PersonalInfoForm :add="personalInfoFormConfig.add" :edit="personalInfoFormConfig.edit" @result="personalInfoFormResult" @close="closeDialog" />

            </v-card-text>
        </v-card>
    </v-dialog>
</template>

<script setup lang="ts">
    import { ref, watch } from 'vue';
    import { type PersonalInfoViewModel, type PersonalInfo } from '@/types/apiInterface';
    import { type PersonalInfoFormConfig } from '@/types/vueInterface';
    import { useStore } from 'vuex';

    import PersonalInfoForm from '@/components/main/basic/PersonalInfoForm.vue';


    const props = defineProps({
        modelValue: {
            type: Boolean,
            required: true,
        },
        add: {
            type: Object as () => PersonalInfoViewModel | null,
            default: null,
        },
        edit: {
            type: Object as () => PersonalInfo | null,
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
    const personalInfoFormConfig = ref<PersonalInfoFormConfig>({
        add: null,
        edit:null
    });


    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
    });


    watch(() => props.add, (newVal) => {
        if (newVal) {
            store.commit('SET_PERSONALDTA', newVal);

            formTitle.value = '新增員工資料';
            personalInfoFormConfig.value.add = newVal;
        }
    });

    watch(() => props.edit, (newVal) => {
        if (newVal) {
            store.commit('SET_PERSONALDTA', newVal);

            formTitle.value = '編輯員工資料';
            personalInfoFormConfig.value.edit = newVal;
        }
    });

    const personalInfoFormResult = (isSuccess: boolean) => {
        if (isSuccess) {
            confirmResult(true);
        }
        else {
            confirmResult(false);
        }

    };

    const confirmResult = (bool: boolean) => {
        emit('result', bool);
        closeDialog();
    };

    const closeDialog = () => {
        emit('update:modelValue', !dialogVisible.value);
    };
</script>
