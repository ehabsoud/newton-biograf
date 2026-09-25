import { render, screen, within } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";
import MoviesPage from "./MoviesPage";
import { getMovies } from "../services/movieService";

vi.mock("../services/movieService", () => ({
    getMovies: vi.fn(),
}));

const mockedGetMovies = vi.mocked(getMovies);

describe("MoviesPage", () => {
    beforeEach(() => {
        vi.clearAllMocks();
    });

    it("filters movies by genre and updates the movie list", async () => {
        const user = userEvent.setup();

        mockedGetMovies
            .mockResolvedValueOnce([
                {
                    id: 1,
                    title: "Inception",
                    description: "A thief enters people's dreams.",
                    durationMinutes: 148,
                    genre: "Sci-Fi",
                    ageRating: 15,
                    posterUrl: null,
                },
                {
                    id: 2,
                    title: "The Lion King",
                    description: "A young lion must reclaim his kingdom.",
                    durationMinutes: 88,
                    genre: "Animation",
                    ageRating: 7,
                    posterUrl: null,
                },
            ])
            .mockResolvedValueOnce([
                {
                    id: 1,
                    title: "Inception",
                    description: "A thief enters people's dreams.",
                    durationMinutes: 148,
                    genre: "Sci-Fi",
                    ageRating: 15,
                    posterUrl: null,
                },
            ]);

        render(<MoviesPage />);

        await screen.findByText("Inception");
        expect(screen.getByText("The Lion King")).toBeInTheDocument();

        await user.selectOptions(
            screen.getByRole("combobox", { name: /genre/i }),
            "Sci-Fi"
        );

        expect(mockedGetMovies).toHaveBeenLastCalledWith("Sci-Fi", undefined);
        expect(await screen.findByText("Inception")).toBeInTheDocument();
        expect(screen.queryByText("The Lion King")).not.toBeInTheDocument();
    });

    it("filters movies by age rating and updates the movie list", async () => {
        const user = userEvent.setup();

        mockedGetMovies
            .mockResolvedValueOnce([
                {
                    id: 1,
                    title: "Inception",
                    description: "A thief enters people's dreams.",
                    durationMinutes: 148,
                    genre: "Sci-Fi",
                    ageRating: 15,
                    posterUrl: null,
                },
                {
                    id: 2,
                    title: "The Lion King",
                    description: "A young lion must reclaim his kingdom.",
                    durationMinutes: 88,
                    genre: "Animation",
                    ageRating: 7,
                    posterUrl: null,
                },
            ])
            .mockResolvedValueOnce([
                {
                    id: 1,
                    title: "Inception",
                    description: "A thief enters people's dreams.",
                    durationMinutes: 148,
                    genre: "Sci-Fi",
                    ageRating: 15,
                    posterUrl: null,
                },
            ]);

        render(<MoviesPage />);

        await screen.findByText("Inception");
        expect(screen.getByText("The Lion King")).toBeInTheDocument();

        await user.selectOptions(
            screen.getByRole("combobox", { name: /age rating/i }),
            "15"
        );

        expect(mockedGetMovies).toHaveBeenLastCalledWith(undefined, 15);
        expect(await screen.findByText("Inception")).toBeInTheDocument();
        expect(screen.queryByText("The Lion King")).not.toBeInTheDocument();
    });

    it("combines genre and age rating filters", async () => {
        const user = userEvent.setup();

        const movies = [
            {
                id: 1,
                title: "Inception",
                description: "A thief enters people's dreams.",
                durationMinutes: 148,
                genre: "Sci-Fi",
                ageRating: 15,
                posterUrl: null,
            },
            {
                id: 2,
                title: "Interstellar",
                description: "Explorers travel through space.",
                durationMinutes: 169,
                genre: "Sci-Fi",
                ageRating: 11,
                posterUrl: null,
            },
            {
                id: 3,
                title: "The Lion King",
                description: "A young lion must reclaim his kingdom.",
                durationMinutes: 88,
                genre: "Animation",
                ageRating: 7,
                posterUrl: null,
            },
        ];

        mockedGetMovies
            .mockResolvedValueOnce(movies)
            .mockResolvedValueOnce([movies[0], movies[1]])
            .mockResolvedValueOnce([movies[0]]);

        render(<MoviesPage />);

        await screen.findByText("Inception");

        await user.selectOptions(
            screen.getByRole("combobox", { name: /genre/i }),
            "Sci-Fi"
        );

        await screen.findByText("Interstellar");

        await user.selectOptions(
            screen.getByRole("combobox", { name: /age rating/i }),
            "15"
        );

        expect(mockedGetMovies).toHaveBeenLastCalledWith("Sci-Fi", 15);

        expect(await screen.findByText("Inception")).toBeInTheDocument();
        expect(screen.queryByText("Interstellar")).not.toBeInTheDocument();
        expect(screen.queryByText("The Lion King")).not.toBeInTheDocument();
    });

    it("fetches and displays movies with all required details", async () => {
        mockedGetMovies.mockResolvedValue([
            {
                id: 1,
                title: "Inception",
                description: "A thief enters people's dreams.",
                durationMinutes: 148,
                genre: "Sci-Fi",
                ageRating: 15,
                posterUrl: null,
            },
            {
                id: 2,
                title: "The Lion King",
                description: "A young lion must reclaim his kingdom.",
                durationMinutes: 88,
                genre: "Animation",
                ageRating: 7,
                posterUrl: null,
            },
        ]);

        render(<MoviesPage />);

        const inceptionTitle = await screen.findByText("Inception");
        const inception = inceptionTitle.closest("article");

        expect(inception).not.toBeNull();
        expect(within(inception!).getByText("Sci-Fi")).toBeInTheDocument();
        expect(within(inception!).getByText("148 min")).toBeInTheDocument();
        expect(within(inception!).getByText("15+")).toBeInTheDocument();
        expect(
            within(inception!).getByText("A thief enters people's dreams.")
        ).toBeInTheDocument();

        const lionKingTitle = screen.getByText("The Lion King");
        const lionKing = lionKingTitle.closest("article");

        expect(lionKing).not.toBeNull();
        expect(within(lionKing!).getByText("Animation")).toBeInTheDocument();
        expect(within(lionKing!).getByText("88 min")).toBeInTheDocument();
        expect(within(lionKing!).getByText("7+")).toBeInTheDocument();
        expect(
            within(lionKing!).getByText("A young lion must reclaim his kingdom.")
        ).toBeInTheDocument();

        expect(mockedGetMovies).toHaveBeenCalled();
    });

    it("shows an empty state when no movies are returned", async () => {
        mockedGetMovies.mockResolvedValue([]);

        render(<MoviesPage />);

        expect(
            await screen.findByText("No movies match the selected filters.")
        ).toBeInTheDocument();
    });

    it("shows an error message when loading movies fails", async () => {
        mockedGetMovies.mockRejectedValue(new Error("Failed to load"));

        render(<MoviesPage />);

        expect(
            await screen.findByText("Could not load movies.")
        ).toBeInTheDocument();
    });
});