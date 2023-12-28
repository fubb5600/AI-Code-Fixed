<template>
    <v-row>
        <v-col cols="12" sm="8">
            <SignInTable />
        </v-col>
        <v-col cols="12" sm="8">
            <EventCalendar />
        </v-col>
    </v-row>
</template>


<script setup lang="ts">
    import SignInTable from "@/views/main/dashboard/dashboardComponents/SignInTable.vue";
    import EventCalendar from "@/views/main/dashboard/dashboardComponents/EventCalendar.vue";
</script>



