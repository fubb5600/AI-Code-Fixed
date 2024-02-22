<template>
    <v-card>
        <v-tabs v-model="tab"
                align-tabs="left">
            <v-tab value="tab-1">
                <v-icon>mdi-note-plus</v-icon>
                員工假別可用假數設定
            </v-tab>

            <v-tab value="tab-2">
                <v-icon>mdi-signal-variant</v-icon>
                勞基法假別設定
            </v-tab>
        </v-tabs>

        <v-window v-model="tab">
            <v-window-item value="tab-1">
                <!--<TakeLeaveSettingView />-->
            </v-window-item>
            <v-window-item value="tab-2">
                <TakeLeaveDaysRuleView />
            </v-window-item>
        </v-window>
    </v-card>
</template>


<script setup lang="ts">
    import { ref } from 'vue';
    //import TakeLeaveSettingView from '@/views/main/system/TakeLeaveSettingView.vue';
    import TakeLeaveDaysRuleView from '@/views/main/system/TakeLeaveDaysRuleView.vue';

    const tab = ref(null);
</script>


