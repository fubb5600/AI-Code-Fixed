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

            <v-card-item class="pa-10">
                <div class="mt-8">
                    <FeeApplyTable :data="feeApplyData" :func="false" />
                </div>
            </v-card-item>

            <v-card-actions class="justify-end bg-warning px-6 py-5">
                <v-btn color="secondary" variant="outlined" size="large" @click="closeDialog">關閉</v-btn>
            </v-card-actions>
        </v-card>
    </v-dialog>
</template>



<script setup lang="ts">
    import { ref, defineProps, watch } from 'vue';
    import { type FeeApply } from '@/types/apiInterface';

    import FeeApplyTable from '@/components/main/fee/FeeApplyTable.vue';


    const props = defineProps({
        modelValue: {
            type: Boolean,
            required: true,
        },
        detail: {
            type: Array as any,
            required: true,
        },
        title: {
            type: String,
            default: ''
        }
    });

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
        'result': [val: Boolean],
    }>();

    const formTitle = ref('');
    const dialogVisible = ref(false);
    const feeApplyData = ref<FeeApply[] | null>([]);


    watch(() => props.detail, (newVal) => {
        feeApplyData.value = newVal;
    });

    watch(() => props.title, (newVal) => {
        formTitle.value = `檢視 [${newVal}] 費用清單`;
    });

    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
    });


    const closeDialog = () => {
        emit('update:modelValue', !dialogVisible.value);
    };
</script>